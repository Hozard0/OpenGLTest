using SharpGL;
using SharpGL.SceneGraph.Primitives;
using SharpGL.SceneGraph.Quadrics;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OpenGLTest
{
    public partial class Form1 : Form
    {
        // Переменная для хранения номера выбранного объекта
        private int currentObject = 1;

        // Переменные для вращения фигуры
        private float rotationAngle = 0.0f;

        // Создаем объекты встроенных 3D-примитивов SharpGL
        private Cube cube = new Cube();
        private Sphere sphere = new Sphere();
        private Cylinder cylinder = new Cylinder();
        private Teapot teapot = new Teapot();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OpenGL gl = openGLControl1.OpenGL;
            gl.ClearColor(0, 0, 0, 1);
            gl.Enable(OpenGL.GL_DEPTH_TEST);

            // Если вы не добавляли таймер через конструктор мышкой, 
            // раскомментируйте эти 3 строки ниже для создания таймера кодом:
            // timer1 = new Timer();
            // timer1.Interval = 20;
            // timer1.Tick += timer1_Tick;
        }

        

        // Кнопка 8 (Старт / Стоп)
        private void button8_Click(object sender, EventArgs e)
        {
            // Переключаем состояние таймера: если работал — выключаем, если стоял — включаем
            if (timer1.Enabled)
            {
                timer1.Stop();
                button8.Text = "Старт";
            }
            else
            {
                timer1.Start();
                button8.Text = "Стоп";
            }
        }

        private void openGLControl1_OpenGLDraw(object sender, RenderEventArgs args)
        {
            OpenGL gl = openGLControl1.OpenGL;
            gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);

            // Матрица проецирования
            gl.MatrixMode(OpenGL.GL_PROJECTION);
            gl.LoadIdentity();
            gl.Rotate(-30, 1, 0, 0);
            gl.Rotate(45, 0, 1, 0);

            // Видовая матрица
            gl.MatrixMode(OpenGL.GL_MODELVIEW);
            gl.LoadIdentity();

            // ВАЖНО: Вращаем всю сцену вокруг своей оси Y на текущий угол rotationAngle
            gl.Rotate(rotationAngle, 0.0f, 1.0f, 0.0f);

            if (radioButton1.Checked) // Каркасный режим (Wireframe)
            {
                gl.Disable(OpenGL.GL_LIGHTING);
                gl.PolygonMode(OpenGL.GL_FRONT_AND_BACK, OpenGL.GL_LINE);
                gl.Color(1.0f, 1.0f, 1.0f);

                DrawObject(gl, currentObject);
            }
            else if (radioButton2.Checked) // Режим с освещением (Solid)
            {
                gl.PolygonMode(OpenGL.GL_FRONT_AND_BACK, OpenGL.GL_FILL);

                gl.Enable(OpenGL.GL_LIGHTING);
                gl.Enable(OpenGL.GL_LIGHT0);
                gl.Enable(OpenGL.GL_DEPTH_TEST);

                float[] global_ambient = { 0.4f, 0.4f, 0.4f, 1.0f };
                float[] light_ambient = { 0.6f, 0.6f, 0.6f, 1.0f };
                float[] light_diffuse = { 0.8f, 0.8f, 0.8f, 1.0f };
                float[] light_position = { 0.0f, 5.0f, 5.0f, 1.0f };

                gl.LightModel(OpenGL.GL_LIGHT_MODEL_AMBIENT, global_ambient);
                gl.Light(OpenGL.GL_LIGHT0, OpenGL.GL_AMBIENT, light_ambient);
                gl.Light(OpenGL.GL_LIGHT0, OpenGL.GL_DIFFUSE, light_diffuse);
                gl.Light(OpenGL.GL_LIGHT0, OpenGL.GL_POSITION, light_position);

                float[] mat_ambient_diffuse = { 0.0f, 0.8f, 0.0f, 1.0f };
                gl.Material(OpenGL.GL_FRONT_AND_BACK, OpenGL.GL_AMBIENT_AND_DIFFUSE, mat_ambient_diffuse);

                gl.Enable(OpenGL.GL_COLOR_MATERIAL);
                gl.ColorMaterial(OpenGL.GL_FRONT_AND_BACK, OpenGL.GL_AMBIENT_AND_DIFFUSE);
                gl.Color(0.0f, 0.8f, 0.0f);

                DrawObject(gl, currentObject);

                gl.Disable(OpenGL.GL_LIGHTING);
            }
        }

        private void DrawObject(OpenGL gl, int obj)
        {
            gl.PushMatrix();

            switch (obj)
            {
                case 1: // Конус
                    double radius = 0.5;
                    double height = 0.75;
                    int segments = 20;

                    if (radioButton2.Checked)
                    {
                        gl.Begin(OpenGL.GL_TRIANGLE_FAN);
                        gl.Normal(0.0f, 1.0f, 0.0f);
                        gl.Vertex(0.0, height, 0.0);
                        for (int i = 0; i <= segments; i++)
                        {
                            double angle = i * 2.0 * Math.PI / segments;
                            double x = radius * Math.Cos(angle);
                            double z = radius * Math.Sin(angle);
                            gl.Normal(x, radius / height, z);
                            gl.Vertex(x, 0.0, z);
                        }
                        gl.End();

                        gl.Begin(OpenGL.GL_TRIANGLE_FAN);
                        gl.Normal(0.0f, -1.0f, 0.0f);
                        gl.Vertex(0.0, 0.0, 0.0);
                        for (int i = segments; i >= 0; i--)
                        {
                            double angle = i * 2.0 * Math.PI / segments;
                            gl.Vertex(radius * Math.Cos(angle), 0.0, radius * Math.Sin(angle));
                        }
                        gl.End();
                    }
                    else
                    {
                        gl.Rotate(-90, 1, 0, 0);
                        var quadricCone = gl.NewQuadric();
                        gl.QuadricDrawStyle(quadricCone, OpenGL.GLU_LINE);
                        gl.Cylinder(quadricCone, radius, 0.0, height, segments, 8);
                        gl.DeleteQuadric(quadricCone);
                    }
                    break;

                case 2: // Куб
                    gl.Scale(0.3, 0.3, 0.3);
                    gl.Begin(OpenGL.GL_QUADS);
                    gl.Normal(0.0f, 0.0f, 1.0f);
                    gl.Vertex(-1.0f, -1.0f, 1.0f); gl.Vertex(1.0f, -1.0f, 1.0f);
                    gl.Vertex(1.0f, 1.0f, 1.0f); gl.Vertex(-1.0f, 1.0f, 1.0f);
                    gl.Normal(0.0f, 0.0f, -1.0f);
                    gl.Vertex(-1.0f, -1.0f, -1.0f); gl.Vertex(-1.0f, 1.0f, -1.0f);
                    gl.Vertex(1.0f, 1.0f, -1.0f); gl.Vertex(1.0f, -1.0f, -1.0f);
                    gl.Normal(0.0f, 1.0f, 0.0f);
                    gl.Vertex(-1.0f, 1.0f, -1.0f); gl.Vertex(-1.0f, 1.0f, 1.0f);
                    gl.Vertex(1.0f, 1.0f, 1.0f); gl.Vertex(1.0f, 1.0f, -1.0f);
                    gl.Normal(0.0f, -1.0f, 0.0f);
                    gl.Vertex(-1.0f, -1.0f, -1.0f); gl.Vertex(1.0f, -1.0f, -1.0f);
                    gl.Vertex(1.0f, -1.0f, 1.0f); gl.Vertex(-1.0f, -1.0f, 1.0f);
                    gl.Normal(1.0f, 0.0f, 0.0f);
                    gl.Vertex(1.0f, -1.0f, -1.0f); gl.Vertex(1.0f, 1.0f, -1.0f);
                    gl.Vertex(1.0f, 1.0f, 1.0f); gl.Vertex(1.0f, -1.0f, 1.0f);
                    gl.Normal(-1.0f, 0.0f, 0.0f);
                    gl.Vertex(-1.0f, -1.0f, -1.0f); gl.Vertex(-1.0f, -1.0f, 1.0f);
                    gl.Vertex(-1.0f, 1.0f, 1.0f); gl.Vertex(-1.0f, 1.0f, -1.0f);
                    gl.End();
                    break;

                case 3: // Цилиндр
                    gl.Rotate(-90, 1, 0, 0);
                    var quadricCyl = gl.NewQuadric();
                    gl.QuadricDrawStyle(quadricCyl, radioButton1.Checked ? OpenGL.GLU_LINE : OpenGL.GLU_FILL);
                    gl.Cylinder(quadricCyl, 0.3, 0.3, 0.75, 16, 16);
                    gl.DeleteQuadric(quadricCyl);
                    break;

                case 4: // Сфера
                    var quadricSphere = gl.NewQuadric();
                    gl.QuadricDrawStyle(quadricSphere, radioButton1.Checked ? OpenGL.GLU_LINE : OpenGL.GLU_FILL);
                    gl.Sphere(quadricSphere, 0.5, 16, 16);
                    gl.DeleteQuadric(quadricSphere);
                    break;

                case 5: // Чайник
                    gl.Scale(0.4, 0.4, 0.4);
                    teapot.Render(gl, SharpGL.SceneGraph.Core.RenderMode.Render);
                    break;

                default:
                    gl.Scale(0.4, 0.4, 0.4);
                    cube.Render(gl, SharpGL.SceneGraph.Core.RenderMode.Render);
                    break;
            }

            gl.PopMatrix();
        }

        private void ChangeObject(int id)
        {
            currentObject = id;
            openGLControl1.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e) { ChangeObject(1); }
        private void button2_Click(object sender, EventArgs e) { ChangeObject(2); }
        private void button3_Click(object sender, EventArgs e) { ChangeObject(3); }
        private void button4_Click(object sender, EventArgs e) { ChangeObject(4); }
        private void button7_Click(object sender, EventArgs e) { ChangeObject(5); }

        private void radioButton1_CheckedChanged(object sender, EventArgs e) { openGLControl1.Invalidate(); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { openGLControl1.Invalidate(); }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            rotationAngle += 2.0f; // Увеличиваем угол поворота на 2 градуса каждый шаг
            if (rotationAngle >= 360.0f) rotationAngle = 0.0f; // Сбрасываем при полном обороте

            openGLControl1.Invalidate(); // Принудительно перерисовываем OpenGL сцену
        }
    }
    
}
