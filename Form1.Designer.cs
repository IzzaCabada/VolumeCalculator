
namespace FinalVolume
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

            pictureBox1 = new PictureBox();
            Button_Calculate = new Button();
            TextBox_Cube_s = new TextBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            TextBox_Cube_V = new TextBox();
            RadioButton_Cube = new RadioButton();
            RadioButton_Prism = new RadioButton();
            groupBox2 = new GroupBox();
            TextBox_Prism_h = new TextBox();
            TextBox_Prism_w = new TextBox();
            label25 = new Label();
            label5 = new Label();
            label6 = new Label();
            Prism_V = new Label();
            label8 = new Label();
            TextBox_Prism_V = new TextBox();
            TextBox_Prism_l = new TextBox();
            RadioButton_Sphere = new RadioButton();
            groupBox3 = new GroupBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            TextBox_Sphere_V = new TextBox();
            TextBox_Sphere_r = new TextBox();
            RadioButton_Cylinder = new RadioButton();
            groupBox4 = new GroupBox();
            label26 = new Label();
            TextBox_Cylinder_h = new TextBox();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            TextBox_Cylinder_V = new TextBox();
            TextBox_Cylinder_r = new TextBox();
            RadioButton_Cone = new RadioButton();
            groupBox5 = new GroupBox();
            label27 = new Label();
            label17 = new Label();
            TextBox_Cone_h = new TextBox();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            TextBox_Cone_V = new TextBox();
            TextBox_Cone_r = new TextBox();
            RadioButton_Pyramid = new RadioButton();
            groupBox6 = new GroupBox();
            label28 = new Label();
            TextBox_Pyramid_h = new TextBox();
            label21 = new Label();
            label22 = new Label();
            label23 = new Label();
            label24 = new Label();
            TextBox_Pyramid_V = new TextBox();
            TextBox_Pyramid_s = new TextBox();
            Button_Clear_Click = new Button();  
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Formulas_Volume;
            pictureBox1.Location = new Point(12, 11);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(492, 611);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Button_Calculate
            // 
            Button_Calculate.BackColor = Color.Lime;
            Button_Calculate.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Calculate.ForeColor = SystemColors.ActiveCaptionText;
            Button_Calculate.Location = new Point(518, 502);
            Button_Calculate.Margin = new Padding(3, 2, 3, 2);
            Button_Calculate.Name = "Button_Calculate";
            Button_Calculate.Size = new Size(494, 52);
            Button_Calculate.TabIndex = 1;
            Button_Calculate.Text = "Calculate";
            Button_Calculate.UseVisualStyleBackColor = false;
            // TextBox_Cube_s
            // 
            TextBox_Cube_s.Location = new Point(66, 59);
            TextBox_Cube_s.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cube_s.Name = "TextBox_Cube_s";
            TextBox_Cube_s.Size = new Size(75, 24);
            TextBox_Cube_s.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Lime;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(TextBox_Cube_V);
            groupBox1.Controls.Add(TextBox_Cube_s);
            groupBox1.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(518, 32);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(238, 128);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cube";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(146, 50);
            label4.Name = "label4";
            label4.Size = new Size(14, 16);
            label4.TabIndex = 7;
            label4.Text = "3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(104, 42);
            label3.Name = "label3";
            label3.Size = new Size(14, 17);
            label3.TabIndex = 6;
            label3.Text = "s";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(20, 84);
            label2.Name = "label2";
            label2.Size = new Size(25, 16);
            label2.TabIndex = 5;
            label2.Text = "V=";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(20, 62);
            label1.Name = "label1";
            label1.Size = new Size(25, 16);
            label1.TabIndex = 4;
            label1.Text = "V=";
            // 
            // TextBox_Cube_V
            // 
            TextBox_Cube_V.Location = new Point(66, 84);
            TextBox_Cube_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cube_V.Name = "TextBox_Cube_V";
            TextBox_Cube_V.Size = new Size(75, 24);
            TextBox_Cube_V.TabIndex = 3;
            // 
            // RadioButton_Cube
            // 
            RadioButton_Cube.AutoSize = true;
            RadioButton_Cube.Location = new Point(504, 32);
            RadioButton_Cube.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Cube.Name = "RadioButton_Cube";
            RadioButton_Cube.Size = new Size(14, 13);
            RadioButton_Cube.TabIndex = 6;
            RadioButton_Cube.TabStop = true;
            RadioButton_Cube.UseVisualStyleBackColor = true;
            // 
            // RadioButton_Prism
            // 
            RadioButton_Prism.AutoSize = true;
            RadioButton_Prism.Location = new Point(761, 32);
            RadioButton_Prism.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Prism.Name = "RadioButton_Prism";
            RadioButton_Prism.Size = new Size(14, 13);
            RadioButton_Prism.TabIndex = 8;
            RadioButton_Prism.TabStop = true;
            RadioButton_Prism.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Yellow;
            groupBox2.Controls.Add(TextBox_Prism_h);
            groupBox2.Controls.Add(TextBox_Prism_w);
            groupBox2.Controls.Add(label25);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(Prism_V);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(TextBox_Prism_V);
            groupBox2.Controls.Add(TextBox_Prism_l);
            groupBox2.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(773, 32);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(238, 128);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Prism";
            // 
            // TextBox_Prism_h
            // 
            TextBox_Prism_h.Location = new Point(161, 58);
            TextBox_Prism_h.Margin = new Padding(3, 2, 3, 2);
            TextBox_Prism_h.Name = "TextBox_Prism_h";
            TextBox_Prism_h.Size = new Size(42, 24);
            TextBox_Prism_h.TabIndex = 10;
            // 
            // TextBox_Prism_w
            // 
            TextBox_Prism_w.Location = new Point(114, 58);
            TextBox_Prism_w.Margin = new Padding(3, 2, 3, 2);
            TextBox_Prism_w.Name = "TextBox_Prism_w";
            TextBox_Prism_w.Size = new Size(42, 24);
            TextBox_Prism_w.TabIndex = 9;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label25.ForeColor = SystemColors.ActiveCaptionText;
            label25.Location = new Point(125, 42);
            label25.Name = "label25";
            label25.Size = new Size(17, 17);
            label25.TabIndex = 8;
            label25.Text = "w";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(172, 43);
            label5.Name = "label5";
            label5.Size = new Size(14, 16);
            label5.TabIndex = 7;
            label5.Text = "h";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(75, 42);
            label6.Name = "label6";
            label6.Size = new Size(12, 17);
            label6.TabIndex = 6;
            label6.Text = "l";
            // 
            // Prism_V
            // 
            Prism_V.AutoSize = true;
            Prism_V.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Prism_V.ForeColor = SystemColors.ActiveCaptionText;
            Prism_V.Location = new Point(20, 84);
            Prism_V.Name = "Prism_V";
            Prism_V.Size = new Size(25, 16);
            Prism_V.TabIndex = 5;
            Prism_V.Text = "V=";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(20, 62);
            label8.Name = "label8";
            label8.Size = new Size(25, 16);
            label8.TabIndex = 4;
            label8.Text = "V=";
            // 
            // TextBox_Prism_V
            // 
            TextBox_Prism_V.Location = new Point(66, 84);
            TextBox_Prism_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Prism_V.Name = "TextBox_Prism_V";
            TextBox_Prism_V.Size = new Size(42, 24);
            TextBox_Prism_V.TabIndex = 3;
            // 
            // TextBox_Prism_l
            // 
            TextBox_Prism_l.Location = new Point(66, 59);
            TextBox_Prism_l.Margin = new Padding(3, 2, 3, 2);
            TextBox_Prism_l.Name = "TextBox_Prism_l";
            TextBox_Prism_l.Size = new Size(42, 24);
            TextBox_Prism_l.TabIndex = 2;
            // 
            // RadioButton_Sphere
            // 
            RadioButton_Sphere.AutoSize = true;
            RadioButton_Sphere.Location = new Point(505, 183);
            RadioButton_Sphere.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Sphere.Name = "RadioButton_Sphere";
            RadioButton_Sphere.Size = new Size(14, 13);
            RadioButton_Sphere.TabIndex = 10;
            RadioButton_Sphere.TabStop = true;
            RadioButton_Sphere.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Orange;
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(TextBox_Sphere_V);
            groupBox3.Controls.Add(TextBox_Sphere_r);
            groupBox3.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(519, 183);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(238, 128);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sphere";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(172, 50);
            label9.Name = "label9";
            label9.Size = new Size(14, 16);
            label9.TabIndex = 7;
            label9.Text = "3";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(104, 42);
            label10.Name = "label10";
            label10.Size = new Size(14, 17);
            label10.TabIndex = 6;
            label10.Text = "r";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(20, 88);
            label11.Name = "label11";
            label11.Size = new Size(25, 16);
            label11.TabIndex = 5;
            label11.Text = "V=";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(20, 62);
            label12.Name = "label12";
            label12.Size = new Size(64, 16);
            label12.TabIndex = 4;
            label12.Text = "V= 4/3 Pi";
            // 
            // TextBox_Sphere_V
            // 
            TextBox_Sphere_V.Location = new Point(52, 85);
            TextBox_Sphere_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Sphere_V.Name = "TextBox_Sphere_V";
            TextBox_Sphere_V.Size = new Size(71, 24);
            TextBox_Sphere_V.TabIndex = 3;
            // 
            // TextBox_Sphere_r
            // 
            TextBox_Sphere_r.Location = new Point(95, 59);
            TextBox_Sphere_r.Margin = new Padding(3, 2, 3, 2);
            TextBox_Sphere_r.Name = "TextBox_Sphere_r";
            TextBox_Sphere_r.Size = new Size(72, 24);
            TextBox_Sphere_r.TabIndex = 2;
            // 
            // RadioButton_Cylinder
            // 
            RadioButton_Cylinder.AutoSize = true;
            RadioButton_Cylinder.Location = new Point(760, 183);
            RadioButton_Cylinder.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Cylinder.Name = "RadioButton_Cylinder";
            RadioButton_Cylinder.Size = new Size(14, 13);
            RadioButton_Cylinder.TabIndex = 9;
            RadioButton_Cylinder.TabStop = true;
            RadioButton_Cylinder.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.DarkOrchid;
            groupBox4.Controls.Add(label26);
            groupBox4.Controls.Add(TextBox_Cylinder_h);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(TextBox_Cylinder_V);
            groupBox4.Controls.Add(TextBox_Cylinder_r);
            groupBox4.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(774, 183);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(238, 128);
            groupBox4.TabIndex = 8;
            groupBox4.TabStop = false;
            groupBox4.Text = "Cylinder";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.ForeColor = SystemColors.ActiveCaptionText;
            label26.Location = new Point(123, 58);
            label26.Name = "label26";
            label26.Size = new Size(16, 17);
            label26.TabIndex = 9;
            label26.Text = "2";
            // 
            // TextBox_Cylinder_h
            // 
            TextBox_Cylinder_h.Location = new Point(146, 58);
            TextBox_Cylinder_h.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cylinder_h.Name = "TextBox_Cylinder_h";
            TextBox_Cylinder_h.Size = new Size(57, 24);
            TextBox_Cylinder_h.TabIndex = 8;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ActiveCaptionText;
            label13.Location = new Point(172, 42);
            label13.Name = "label13";
            label13.Size = new Size(14, 16);
            label13.TabIndex = 7;
            label13.Text = "h";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.ActiveCaptionText;
            label14.Location = new Point(85, 42);
            label14.Name = "label14";
            label14.Size = new Size(14, 17);
            label14.TabIndex = 6;
            label14.Text = "r";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label15.ForeColor = SystemColors.ActiveCaptionText;
            label15.Location = new Point(20, 84);
            label15.Name = "label15";
            label15.Size = new Size(25, 16);
            label15.TabIndex = 5;
            label15.Text = "V=";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label16.ForeColor = SystemColors.ActiveCaptionText;
            label16.Location = new Point(20, 62);
            label16.Name = "label16";
            label16.Size = new Size(42, 16);
            label16.TabIndex = 4;
            label16.Text = "V= Pi";
            // 
            // TextBox_Cylinder_V
            // 
            TextBox_Cylinder_V.Location = new Point(66, 84);
            TextBox_Cylinder_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cylinder_V.Name = "TextBox_Cylinder_V";
            TextBox_Cylinder_V.Size = new Size(110, 24);
            TextBox_Cylinder_V.TabIndex = 3;
            // 
            // TextBox_Cylinder_r
            // 
            TextBox_Cylinder_r.Location = new Point(66, 59);
            TextBox_Cylinder_r.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cylinder_r.Name = "TextBox_Cylinder_r";
            TextBox_Cylinder_r.Size = new Size(52, 24);
            TextBox_Cylinder_r.TabIndex = 2;
            // 
            // RadioButton_Cone
            // 
            RadioButton_Cone.AutoSize = true;
            RadioButton_Cone.Location = new Point(503, 351);
            RadioButton_Cone.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Cone.Name = "RadioButton_Cone";
            RadioButton_Cone.Size = new Size(14, 13);
            RadioButton_Cone.TabIndex = 9;
            RadioButton_Cone.TabStop = true;
            RadioButton_Cone.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.CornflowerBlue;
            groupBox5.Controls.Add(label27);
            groupBox5.Controls.Add(label17);
            groupBox5.Controls.Add(TextBox_Cone_h);
            groupBox5.Controls.Add(label18);
            groupBox5.Controls.Add(label19);
            groupBox5.Controls.Add(label20);
            groupBox5.Controls.Add(TextBox_Cone_V);
            groupBox5.Controls.Add(TextBox_Cone_r);
            groupBox5.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox5.Location = new Point(519, 351);
            groupBox5.Margin = new Padding(3, 2, 3, 2);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(3, 2, 3, 2);
            groupBox5.Size = new Size(238, 128);
            groupBox5.TabIndex = 8;
            groupBox5.TabStop = false;
            groupBox5.Text = "Cone";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.ForeColor = SystemColors.ActiveCaptionText;
            label27.Location = new Point(198, 43);
            label27.Name = "label27";
            label27.Size = new Size(16, 17);
            label27.TabIndex = 9;
            label27.Text = "h";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = SystemColors.ActiveCaptionText;
            label17.Location = new Point(146, 59);
            label17.Name = "label17";
            label17.Size = new Size(15, 17);
            label17.TabIndex = 8;
            label17.Text = "2";
            // 
            // TextBox_Cone_h
            // 
            TextBox_Cone_h.Location = new Point(163, 59);
            TextBox_Cone_h.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cone_h.Name = "TextBox_Cone_h";
            TextBox_Cone_h.Size = new Size(50, 24);
            TextBox_Cone_h.TabIndex = 7;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = SystemColors.ActiveCaptionText;
            label18.Location = new Point(104, 42);
            label18.Name = "label18";
            label18.Size = new Size(14, 17);
            label18.TabIndex = 6;
            label18.Text = "r";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label19.ForeColor = SystemColors.ActiveCaptionText;
            label19.Location = new Point(20, 84);
            label19.Name = "label19";
            label19.Size = new Size(25, 16);
            label19.TabIndex = 5;
            label19.Text = "V=";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label20.ForeColor = SystemColors.ActiveCaptionText;
            label20.Location = new Point(20, 62);
            label20.Name = "label20";
            label20.Size = new Size(64, 16);
            label20.TabIndex = 4;
            label20.Text = "V= 1/3 Pi";
            // 
            // TextBox_Cone_V
            // 
            TextBox_Cone_V.Location = new Point(66, 84);
            TextBox_Cone_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cone_V.Name = "TextBox_Cone_V";
            TextBox_Cone_V.Size = new Size(110, 24);
            TextBox_Cone_V.TabIndex = 3;
            // 
            // TextBox_Cone_r
            // 
            TextBox_Cone_r.Location = new Point(92, 59);
            TextBox_Cone_r.Margin = new Padding(3, 2, 3, 2);
            TextBox_Cone_r.Name = "TextBox_Cone_r";
            TextBox_Cone_r.Size = new Size(50, 24);
            TextBox_Cone_r.TabIndex = 2;
            // 
            // RadioButton_Pyramid
            // 
            RadioButton_Pyramid.AutoSize = true;
            RadioButton_Pyramid.Location = new Point(760, 351);
            RadioButton_Pyramid.Margin = new Padding(3, 2, 3, 2);
            RadioButton_Pyramid.Name = "RadioButton_Pyramid";
            RadioButton_Pyramid.Size = new Size(14, 13);
            RadioButton_Pyramid.TabIndex = 9;
            RadioButton_Pyramid.TabStop = true;
            RadioButton_Pyramid.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            groupBox6.BackColor = Color.Red;
            groupBox6.Controls.Add(label28);
            groupBox6.Controls.Add(TextBox_Pyramid_h);
            groupBox6.Controls.Add(label21);
            groupBox6.Controls.Add(label22);
            groupBox6.Controls.Add(label23);
            groupBox6.Controls.Add(label24);
            groupBox6.Controls.Add(TextBox_Pyramid_V);
            groupBox6.Controls.Add(TextBox_Pyramid_s);
            groupBox6.Font = new Font("Times New Roman", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox6.Location = new Point(774, 351);
            groupBox6.Margin = new Padding(3, 2, 3, 2);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(3, 2, 3, 2);
            groupBox6.Size = new Size(238, 128);
            groupBox6.TabIndex = 8;
            groupBox6.TabStop = false;
            groupBox6.Text = "Pyramid";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label28.ForeColor = SystemColors.ActiveCaptionText;
            label28.Location = new Point(146, 58);
            label28.Name = "label28";
            label28.Size = new Size(14, 16);
            label28.TabIndex = 9;
            label28.Text = "2";
            // 
            // TextBox_Pyramid_h
            // 
            TextBox_Pyramid_h.Location = new Point(161, 58);
            TextBox_Pyramid_h.Margin = new Padding(3, 2, 3, 2);
            TextBox_Pyramid_h.Name = "TextBox_Pyramid_h";
            TextBox_Pyramid_h.Size = new Size(70, 24);
            TextBox_Pyramid_h.TabIndex = 8;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label21.ForeColor = SystemColors.ActiveCaptionText;
            label21.Location = new Point(187, 43);
            label21.Name = "label21";
            label21.Size = new Size(14, 16);
            label21.TabIndex = 7;
            label21.Text = "h";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = SystemColors.ActiveCaptionText;
            label22.Location = new Point(104, 42);
            label22.Name = "label22";
            label22.Size = new Size(14, 17);
            label22.TabIndex = 6;
            label22.Text = "s";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label23.ForeColor = SystemColors.ActiveCaptionText;
            label23.Location = new Point(20, 84);
            label23.Name = "label23";
            label23.Size = new Size(25, 16);
            label23.TabIndex = 5;
            label23.Text = "V=";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Times New Roman", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label24.ForeColor = SystemColors.ActiveCaptionText;
            label24.Location = new Point(20, 62);
            label24.Name = "label24";
            label24.Size = new Size(47, 16);
            label24.TabIndex = 4;
            label24.Text = "V= 1/3";
            // 
            // TextBox_Pyramid_V
            // 
            TextBox_Pyramid_V.Location = new Point(66, 84);
            TextBox_Pyramid_V.Margin = new Padding(3, 2, 3, 2);
            TextBox_Pyramid_V.Name = "TextBox_Pyramid_V";
            TextBox_Pyramid_V.Size = new Size(110, 24);
            TextBox_Pyramid_V.TabIndex = 3;
            // 
            // TextBox_Pyramid_s
            // 
            TextBox_Pyramid_s.Location = new Point(75, 58);
            TextBox_Pyramid_s.Margin = new Padding(3, 2, 3, 2);
            TextBox_Pyramid_s.Name = "TextBox_Pyramid_s";
            TextBox_Pyramid_s.Size = new Size(70, 24);
            TextBox_Pyramid_s.TabIndex = 2;
            // 
            // Button_Clear_Click
            // 
            Button_Clear_Click.BackColor = Color.IndianRed;
            Button_Clear_Click.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Clear_Click.ForeColor = SystemColors.ActiveCaptionText;
            Button_Clear_Click.Location = new Point(518, 558);
            Button_Clear_Click.Margin = new Padding(3, 2, 3, 2);
            Button_Clear_Click.Name = "Button_Clear_Click";
            Button_Clear_Click.Size = new Size(494, 52);
            Button_Clear_Click.TabIndex = 11;
            Button_Clear_Click.Text = "Clear";
            Button_Clear_Click.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1022, 621);
            Controls.Add(Button_Clear_Click);
            Controls.Add(RadioButton_Pyramid);
            Controls.Add(RadioButton_Cone);
            Controls.Add(groupBox6);
            Controls.Add(RadioButton_Cylinder);
            Controls.Add(groupBox5);
            Controls.Add(RadioButton_Sphere);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(RadioButton_Prism);
            Controls.Add(groupBox2);
            Controls.Add(RadioButton_Cube);
            Controls.Add(groupBox1);
            Controls.Add(Button_Calculate);
            Controls.Add(pictureBox1);
            ForeColor = SystemColors.ActiveCaption;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Action<object, EventArgs> Button()
        {
            throw new NotImplementedException();
        }
        #endregion
        private PictureBox pictureBox1;
        private Button Button_Calculate;
        private TextBox TextBox_Cube_s;
        private GroupBox groupBox1;
        private TextBox TextBox_Cube_V;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private RadioButton RadioButton_Cube;
        private RadioButton RadioButton_Prism;
        private GroupBox groupBox2;
        private Label label5;
        private Label label6;
        private Label Prism_V;
        private Label label8;
        private TextBox TextBox_Prism_V;
        private TextBox TextBox_Prism_l;
        private RadioButton RadioButton_Sphere;
        private GroupBox groupBox3;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox TextBox_Sphere_V;
        private TextBox TextBox_Sphere_r;
        private RadioButton RadioButton_Cylinder;
        private GroupBox groupBox4;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private TextBox TextBox_Cylinder_V;
        private TextBox TextBox_Cylinder_r;
        private RadioButton RadioButton_Cone;
        private GroupBox groupBox5;
        private Label label18;
        private Label label19;
        private Label label20;
        private TextBox TextBox_Cone_V;
        private TextBox TextBox_Cone_r;
        private RadioButton RadioButton_Pyramid;
        private GroupBox groupBox6;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private TextBox TextBox_Pyramid_V;
        private TextBox TextBox_Pyramid_s;
        private Label label25;
        private TextBox TextBox_Prism_h;
        private TextBox TextBox_Prism_w;
        private TextBox TextBox_Cylinder_h;
        private Label label26;
        private Label label27;
        private Label label17;
        private TextBox TextBox_Cone_h;
        private TextBox TextBox_Pyramid_h;
        private Label label28;
        private Button Button_Clear_Click;
    }

} 