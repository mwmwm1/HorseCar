namespace HorseCar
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
            btnSwitchPilot = new Button();
            btnSwitchTrainer = new Button();
            btnLoadCarDir = new Button();
            txtCarPath = new TextBox();
            txtTubPath = new TextBox();
            groupBox1 = new GroupBox();
            picMainView = new PictureBox();
            groupBox2 = new GroupBox();
            button5 = new Button();
            btnLoadTub = new Button();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button6 = new Button();
            panel1 = new Panel();
            button7 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMainView).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnSwitchPilot
            // 
            btnSwitchPilot.BackColor = Color.DarkGreen;
            btnSwitchPilot.ForeColor = Color.Ivory;
            btnSwitchPilot.Location = new Point(5, 5);
            btnSwitchPilot.Name = "btnSwitchPilot";
            btnSwitchPilot.Size = new Size(487, 35);
            btnSwitchPilot.TabIndex = 0;
            btnSwitchPilot.Text = "자율주행 테스트";
            btnSwitchPilot.UseVisualStyleBackColor = false;
            // 
            // btnSwitchTrainer
            // 
            btnSwitchTrainer.BackColor = Color.DarkGreen;
            btnSwitchTrainer.Location = new Point(492, 5);
            btnSwitchTrainer.Name = "btnSwitchTrainer";
            btnSwitchTrainer.Size = new Size(490, 35);
            btnSwitchTrainer.TabIndex = 1;
            btnSwitchTrainer.Text = "훈련 모드로 전환";
            btnSwitchTrainer.UseVisualStyleBackColor = false;
            // 
            // btnLoadCarDir
            // 
            btnLoadCarDir.BackColor = Color.DarkGreen;
            btnLoadCarDir.Location = new Point(5, 40);
            btnLoadCarDir.Name = "btnLoadCarDir";
            btnLoadCarDir.Size = new Size(165, 35);
            btnLoadCarDir.TabIndex = 2;
            btnLoadCarDir.Text = "자동차 폴더 불러오기";
            btnLoadCarDir.UseVisualStyleBackColor = false;
            // 
            // txtCarPath
            // 
            txtCarPath.BackColor = Color.DarkGreen;
            txtCarPath.Location = new Point(170, 41);
            txtCarPath.Multiline = true;
            txtCarPath.Name = "txtCarPath";
            txtCarPath.Size = new Size(322, 34);
            txtCarPath.TabIndex = 4;
            // 
            // txtTubPath
            // 
            txtTubPath.BackColor = Color.DarkGreen;
            txtTubPath.Location = new Point(655, 41);
            txtTubPath.Multiline = true;
            txtTubPath.Name = "txtTubPath";
            txtTubPath.Size = new Size(327, 34);
            txtTubPath.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button6);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.Ivory;
            groupBox1.Location = new Point(657, 80);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(325, 300);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "영상 컨트롤러";
            // 
            // picMainView
            // 
            picMainView.Location = new Point(256, 80);
            picMainView.Name = "picMainView";
            picMainView.Size = new Size(400, 300);
            picMainView.TabIndex = 7;
            picMainView.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Green;
            groupBox2.ForeColor = Color.Ivory;
            groupBox2.Location = new Point(5, 81);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(245, 299);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "실시간 주행 데이터";
            // 
            // button5
            // 
            button5.Location = new Point(6, 0);
            button5.Name = "button5";
            button5.Size = new Size(155, 40);
            button5.TabIndex = 9;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // btnLoadTub
            // 
            btnLoadTub.BackColor = Color.DarkGreen;
            btnLoadTub.Location = new Point(491, 41);
            btnLoadTub.Name = "btnLoadTub";
            btnLoadTub.Size = new Size(165, 35);
            btnLoadTub.TabIndex = 10;
            btnLoadTub.Text = "주행 데이터 불러오기";
            btnLoadTub.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.BackColor = Color.DarkGreen;
            label1.Location = new Point(1, 16);
            label1.Name = "label1";
            label1.Size = new Size(160, 55);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.BackColor = Color.DarkGreen;
            label2.Location = new Point(162, 16);
            label2.Name = "label2";
            label2.Size = new Size(160, 55);
            label2.TabIndex = 1;
            label2.Text = "label2";
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Font = new Font("맑은 고딕", 13F);
            button1.ForeColor = Color.Ivory;
            button1.Location = new Point(1, 69);
            button1.Name = "button1";
            button1.Size = new Size(160, 55);
            button1.TabIndex = 2;
            button1.Text = "<";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Green;
            button2.Font = new Font("맑은 고딕", 13F);
            button2.ForeColor = Color.Ivory;
            button2.Location = new Point(162, 69);
            button2.Name = "button2";
            button2.Size = new Size(160, 55);
            button2.TabIndex = 3;
            button2.Text = ">";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Green;
            button3.Font = new Font("맑은 고딕", 13F);
            button3.ForeColor = Color.Ivory;
            button3.Location = new Point(1, 125);
            button3.Name = "button3";
            button3.Size = new Size(160, 55);
            button3.TabIndex = 4;
            button3.Text = "<<";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.Green;
            button4.Font = new Font("맑은 고딕", 13F);
            button4.ForeColor = Color.Ivory;
            button4.Location = new Point(162, 125);
            button4.Name = "button4";
            button4.Size = new Size(160, 55);
            button4.TabIndex = 5;
            button4.Text = ">>";
            button4.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.Green;
            button6.BackgroundImageLayout = ImageLayout.Center;
            button6.Font = new Font("맑은 고딕", 15F);
            button6.ForeColor = Color.Ivory;
            button6.Location = new Point(1, 181);
            button6.Name = "button6";
            button6.Size = new Size(321, 60);
            button6.TabIndex = 6;
            button6.Text = "일시정지";
            button6.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(button11);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button9);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button5);
            panel1.Location = new Point(5, 381);
            panel1.Name = "panel1";
            panel1.Size = new Size(977, 83);
            panel1.TabIndex = 11;
            // 
            // button7
            // 
            button7.Location = new Point(167, 0);
            button7.Name = "button7";
            button7.Size = new Size(155, 40);
            button7.TabIndex = 10;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Location = new Point(489, 0);
            button9.Name = "button9";
            button9.Size = new Size(155, 40);
            button9.TabIndex = 12;
            button9.Text = "button9";
            button9.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Location = new Point(650, 0);
            button10.Name = "button10";
            button10.Size = new Size(155, 40);
            button10.TabIndex = 13;
            button10.Text = "button10";
            button10.UseVisualStyleBackColor = true;
            // 
            // button11
            // 
            button11.Location = new Point(811, 0);
            button11.Name = "button11";
            button11.Size = new Size(155, 40);
            button11.TabIndex = 14;
            button11.Text = "button11";
            button11.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(984, 535);
            Controls.Add(panel1);
            Controls.Add(btnLoadTub);
            Controls.Add(groupBox2);
            Controls.Add(picMainView);
            Controls.Add(groupBox1);
            Controls.Add(txtTubPath);
            Controls.Add(txtCarPath);
            Controls.Add(btnLoadCarDir);
            Controls.Add(btnSwitchTrainer);
            Controls.Add(btnSwitchPilot);
            ForeColor = Color.Ivory;
            Name = "Form1";
            Text = "HorseCar v1.0";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picMainView).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSwitchPilot;
        private Button btnSwitchTrainer;
        private Button btnLoadCarDir;
        private TextBox txtCarPath;
        private TextBox txtTubPath;
        private GroupBox groupBox1;
        private PictureBox picMainView;
        private GroupBox groupBox2;
        private Button button5;
        private Button btnLoadTub;
        private Button button6;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label2;
        private Label label1;
        private Panel panel1;
        private Button button9;
        private Button button7;
        private Button button11;
        private Button button10;
    }
}
