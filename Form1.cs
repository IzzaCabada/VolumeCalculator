namespace FinalVolume
{
    public partial class Form1 : Form
    {
        const double Pi = 3.14;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void Button_Calculate_Click(object sender, EventArgs e)
        {
            if (RadioButton_Cube.Checked == true)
            {
                double Cube_s;
                double Cube_V;

                Cube_s = double.Parse(TextBox_Cube_s.Text);
                Cube_V = Math.Pow(Cube_s, 3);
                TextBox_Cube_V.Text = Cube_V.ToString();

            }
            if (RadioButton_Cylinder.Checked == true)
            {
                double Cylinder_r;
                double Cylinder_h;
                double Cylinder_V;
                Cylinder_r = double.Parse(TextBox_Cylinder_r.Text);
                Cylinder_h = double.Parse(TextBox_Cylinder_h.Text);
                Cylinder_V = double.Pi * Math.Pow(Cylinder_r, 2) * Cylinder_h; //Formula: V = Pi * r^2 * h
                TextBox_Cylinder_V.Text = Cylinder_V.ToString();
            }

            if (RadioButton_Sphere.Checked == true)
            {
                double Sphere_r;
                double Sphere_V;
                Sphere_r = double.Parse(TextBox_Sphere_r.Text);
                Sphere_V = (4.18 / 3.0) * Math.PI * Math.Pow(Sphere_r, 3);
                TextBox_Sphere_V.Text = Sphere_V.ToString();
            }
            if (RadioButton_Prism.Checked == true)
            {
                double Prism_l; double Prism_w; double Prism_h;
                double Prism_V;

                Prism_l = double.Parse(TextBox_Prism_l.Text);
                Prism_w = double.Parse(TextBox_Prism_w.Text);
                Prism_h = double.Parse(TextBox_Prism_h.Text);
                Prism_V = Prism_l * Prism_w * Prism_h;
                TextBox_Prism_V.Text = Prism_V.ToString();
            }

            if (RadioButton_Pyramid.Checked == true)
            {
                double Pyramid_s; double Pyramid_h;
                double Pyramid_V;

                Pyramid_s = double.Parse(TextBox_Pyramid_s.Text);
                Pyramid_h = double.Parse(TextBox_Pyramid_h.Text);
                Pyramid_V = (1.0 / 3.0) * Math.Pow(Pyramid_s, 2) * Pyramid_h; //Formula: V = (1/3) * 5^3 * h
                TextBox_Pyramid_V.Text = Pyramid_V.ToString();
            }
            if (RadioButton_Cone.Checked == true)
            {
                double Cone_r;
                double Cone_h;
                double Cone_V;
                Cone_r = double.Parse(TextBox_Cone_r.Text);
                Cone_h = double.Parse(TextBox_Cone_h.Text);
                Cone_V = (1.0 / 3.0) * Math.PI * Math.Pow(Cone_r, 2) * Cone_h; // Formula: V = (1/3) ? r² h
                TextBox_Cone_V.Text = Cone_V.ToString();
            }
        }

        private void Button_Clear (object sender, EventArgs e)
        {
            TextBox_Cube_s.Text = "";
            TextBox_Cube_V.Text = "";

            TextBox_Cylinder_r.Text = "";
            TextBox_Cylinder_h.Text = "";
            TextBox_Cylinder_V.Text = "";

            TextBox_Cone_r.Text = "";
            TextBox_Cone_h.Text = "";
            TextBox_Cone_V.Text = "";

            TextBox_Sphere_r.Text = "";
            TextBox_Sphere_V.Text = "";

            TextBox_Prism_l.Text = "";
            TextBox_Prism_w.Text = "";
            TextBox_Prism_h.Text = "";
            TextBox_Prism_V.Text = "";

            TextBox_Pyramid_s.Text = "";
            TextBox_Pyramid_h.Text = "";
            TextBox_Pyramid_V.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
