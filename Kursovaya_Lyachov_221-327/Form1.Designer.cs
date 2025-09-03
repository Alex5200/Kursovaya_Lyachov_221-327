namespace Kursovaya_Lyachov_221_327
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxCamera = new PictureBox();
            pictureBoxMap = new PictureBox();
            buttonStart = new Button();
            buttonStop = new Button();
            buttonExportTiles = new Button();
            labelCamera = new Label();
            labelMap = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMap).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCamera
            // 
            pictureBoxCamera.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxCamera.Location = new Point(12, 32);
            pictureBoxCamera.Name = "pictureBoxCamera";
            pictureBoxCamera.Size = new Size(400, 300);
            pictureBoxCamera.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCamera.TabIndex = 0;
            pictureBoxCamera.TabStop = false;
            // 
            // pictureBoxMap
            // 
            pictureBoxMap.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxMap.Location = new Point(430, 32);
            pictureBoxMap.Name = "pictureBoxMap";
            pictureBoxMap.Size = new Size(400, 300);
            pictureBoxMap.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMap.TabIndex = 1;
            pictureBoxMap.TabStop = false;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(12, 350);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(120, 30);
            buttonStart.TabIndex = 2;
            buttonStart.Text = "Старт";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click_1;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(150, 350);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(120, 30);
            buttonStop.TabIndex = 3;
            buttonStop.Text = "Стоп";
            buttonStop.UseVisualStyleBackColor = true;
            // 
            // buttonExportTiles
            // 
            buttonExportTiles.Location = new Point(430, 350);
            buttonExportTiles.Name = "buttonExportTiles";
            buttonExportTiles.Size = new Size(200, 30);
            buttonExportTiles.TabIndex = 4;
            buttonExportTiles.Text = "Экспортировать тайлы";
            buttonExportTiles.UseVisualStyleBackColor = true;
            // 
            // labelCamera
            // 
            labelCamera.AutoSize = true;
            labelCamera.Location = new Point(12, 12);
            labelCamera.Name = "labelCamera";
            labelCamera.Size = new Size(48, 15);
            labelCamera.TabIndex = 5;
            labelCamera.Text = "Камера";
            // 
            // labelMap
            // 
            labelMap.AutoSize = true;
            labelMap.Location = new Point(430, 12);
            labelMap.Name = "labelMap";
            labelMap.Size = new Size(38, 15);
            labelMap.TabIndex = 6;
            labelMap.Text = "Карта";
            // 
            // Form1
            // 
            ClientSize = new Size(850, 400);
            Controls.Add(pictureBoxCamera);
            Controls.Add(pictureBoxMap);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Controls.Add(buttonExportTiles);
            Controls.Add(labelCamera);
            Controls.Add(labelMap);
            Name = "Form1";
            Text = "Картирование поверхности с AR-метками";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxCamera;
        private System.Windows.Forms.PictureBox pictureBoxMap;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Button buttonExportTiles;
        private System.Windows.Forms.Label labelCamera;
        private System.Windows.Forms.Label labelMap;
    }
}
