using OpenCvSharp;
using OpenCvSharp.Aruco;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp.Extensions;

namespace Kursovaya_Lyachov_221_327
{
    public partial class Form1 : Form
    {
        private VideoCapture capture;
        private bool isRunning = false;
        private Task cameraTask;
        private Dictionary<int, Point2f[]> detectedMarkers = new();
        private Mat mapImage = new();
        private int tileSize = 200; // Размер тайла в пикселях

        public Form1()
        {
            InitializeComponent();
            buttonStart.Click += ButtonStart_Click;
            buttonStop.Click += ButtonStop_Click;
            buttonExportTiles.Click += ButtonExportTiles_Click;
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            if (isRunning) return;
            isRunning = true;
            buttonStart.Enabled = false;
            buttonStop.Enabled = true;

            capture = new VideoCapture(0);
            if (!capture.IsOpened())
            {
                MessageBox.Show("Не удалось открыть камеру.");
                isRunning = false;
                buttonStart.Enabled = true;
                buttonStop.Enabled = false;
                return;
            }
            cameraTask = Task.Run(ProcessCamera);
        }

        private void ButtonStop_Click(object sender, EventArgs e)
        {
            if (!isRunning) return;
            isRunning = false;
            buttonStart.Enabled = true;
            buttonStop.Enabled = false;

            cameraTask?.Wait(); // Дождаться завершения потока
            capture?.Release();
            capture?.Dispose();
            capture = null;
        }

        private void ButtonExportTiles_Click(object sender, EventArgs e)
        {
            ExportTiles();
            MessageBox.Show("Тайлы экспортированы.");
        }

        private void ProcessCamera()
        {
            var dict = CvAruco.GetPredefinedDictionary(PredefinedDictionaryName.Dict4X4_50);
            var parameters = new DetectorParameters();

            while (isRunning)
            {
                using var frame = new Mat();
                if (!capture.Read(frame) || frame.Empty())
                    continue;

                // Детекция AR-меток
                CvAruco.DetectMarkers(frame, dict, out Point2f[][] corners, out int[] ids, parameters, out _);

                if (ids.Length > 0)
                {
                    // Сохраняем маркеры
                    for (int i = 0; i < ids.Length; i++)
                        detectedMarkers[ids[i]] = corners[i];

                    // Визуализация маркеров
                    CvAruco.DrawDetectedMarkers(frame, corners, ids);

                    // Преобразование перспективы (гомография) для проекции на карту
                    var warped = WarpToMap(frame, corners[0]);
                    UpdateMap(warped, ids[0]);
                }

                // Отображение текущего кадра
                var bmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(frame);
                pictureBoxCamera.Invoke((Action)(() => pictureBoxCamera.Image = bmp));

                // Отображение карты
                if (!mapImage.Empty())
                {
                    var mapBmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(mapImage);
                    pictureBoxMap.Invoke((Action)(() => pictureBoxMap.Image = mapBmp));
                }
            }
        }

        // Преобразование перспективы по первой найденной метке
        private Mat WarpToMap(Mat frame, Point2f[] markerCorners)
        {
            // Пример: проецируем область вокруг метки в квадрат tileSize x tileSize
            var srcPts = markerCorners;
            var dstPts = new[]
            {
                new Point2f(0, 0),
                new Point2f(tileSize-1, 0),
                new Point2f(tileSize-1, tileSize-1),
                new Point2f(0, tileSize-1)
            };
            var homography = Cv2.GetPerspectiveTransform(srcPts, dstPts);
            var warped = new Mat();
            Cv2.WarpPerspective(frame, warped, homography, new OpenCvSharp.Size(tileSize, tileSize));
            return warped;
        }

        // Вклеивание тайла в карту с учётом позиции метки
        private void UpdateMap(Mat tile, int markerId)
        {
            // Пример: вычисляем позицию тайла по ID метки (реально — по координатам)
            int x = markerId % 5;
            int y = markerId / 5;
            if (mapImage.Empty())
                mapImage = new Mat(tileSize * 5, tileSize * 5, MatType.CV_8UC3, Scalar.All(255));
            var roi = new Rect(x * tileSize, y * tileSize, tileSize, tileSize);
            tile.CopyTo(new Mat(mapImage, roi));
        }

        // Экспорт карты в тайлы
        private void ExportTiles()
        {
            if (mapImage.Empty()) return;
            Directory.CreateDirectory("tiles");
            int tilesX = mapImage.Width / tileSize;
            int tilesY = mapImage.Height / tileSize;
            for (int y = 0; y < tilesY; y++)
            {
                for (int x = 0; x < tilesX; x++)
                {
                    var roi = new Rect(x * tileSize, y * tileSize, tileSize, tileSize);
                    using var tile = new Mat(mapImage, roi);
                    tile.SaveImage($"tiles/tile_{x}_{y}.png");
                }
            }
        }

        private void buttonStart_Click_1(object sender, EventArgs e)
        {

        }
    }
}
