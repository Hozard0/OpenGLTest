namespace OpenGLTest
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
            components = new System.ComponentModel.Container();
            openGLControl1 = new SharpGL.OpenGLControl();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button7 = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            button8 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)openGLControl1).BeginInit();
            SuspendLayout();
            // 
            // openGLControl1
            // 
            openGLControl1.DrawFPS = true;
            openGLControl1.Location = new Point(13, 12);
            openGLControl1.Margin = new Padding(4, 3, 4, 3);
            openGLControl1.Name = "openGLControl1";
            openGLControl1.OpenGLVersion = SharpGL.Version.OpenGLVersion.OpenGL2_1;
            openGLControl1.RenderContextType = SharpGL.RenderContextType.NativeWindow;
            openGLControl1.RenderTrigger = SharpGL.RenderTrigger.TimerBased;
            openGLControl1.Size = new Size(580, 426);
            openGLControl1.TabIndex = 0;
            openGLControl1.OpenGLDraw += openGLControl1_OpenGLDraw;
            // 
            // button1
            // 
            button1.Location = new Point(600, 12);
            button1.Name = "button1";
            button1.Size = new Size(188, 34);
            button1.TabIndex = 1;
            button1.Text = "Конус";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(600, 52);
            button2.Name = "button2";
            button2.Size = new Size(188, 34);
            button2.TabIndex = 2;
            button2.Text = "Куб";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(600, 92);
            button3.Name = "button3";
            button3.Size = new Size(188, 34);
            button3.TabIndex = 3;
            button3.Text = "Цилиндр";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(600, 132);
            button4.Name = "button4";
            button4.Size = new Size(188, 34);
            button4.TabIndex = 6;
            button4.Text = "Сфера";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button7
            // 
            button7.Location = new Point(600, 172);
            button7.Name = "button7";
            button7.Size = new Size(188, 34);
            button7.TabIndex = 7;
            button7.Text = "Чайник";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(602, 292);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(49, 19);
            radioButton1.TabIndex = 8;
            radioButton1.TabStop = true;
            radioButton1.Text = "Wire";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(602, 317);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(51, 19);
            radioButton2.TabIndex = 9;
            radioButton2.TabStop = true;
            radioButton2.Text = "Solid";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // button8
            // 
            button8.Location = new Point(686, 301);
            button8.Name = "button8";
            button8.Size = new Size(102, 35);
            button8.TabIndex = 10;
            button8.Text = "Старт";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(800, 450);
            Controls.Add(button8);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(button7);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(openGLControl1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Примитивы OpenGL";
            ((System.ComponentModel.ISupportInitialize)openGLControl1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SharpGL.OpenGLControl openGLControl1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button7;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Button button8;
        private System.Windows.Forms.Timer timer1;
    }
}
