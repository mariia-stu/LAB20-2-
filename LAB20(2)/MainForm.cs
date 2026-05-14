using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace LAB20
{
    public class MainForm : Form
    {
        private TextBox xTextBox;
        private TextBox yTextBox;
        private Button calculateButton;
        private Button clearButton;
        private TextBox resultTextBox;

        public MainForm()
        {
            InitializeInterface();
        }

        private void InitializeInterface()
        {
            Text = "Перетворення комплексного числа";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(650, 470);
            MinimumSize = new Size(600, 420);
            BackColor = Color.FromArgb(245, 247, 250);

            Label titleLabel = new Label();
            titleLabel.Text = "Переведення z = x + iy у тригонометричну форму";
            titleLabel.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            titleLabel.Location = new Point(25, 20);
            titleLabel.Size = new Size(580, 35);

            Label xLabel = new Label();
            xLabel.Text = "Введіть x:";
            xLabel.Font = new Font("Segoe UI", 10);
            xLabel.Location = new Point(30, 80);
            xLabel.AutoSize = true;

            xTextBox = new TextBox();
            xTextBox.Font = new Font("Segoe UI", 10);
            xTextBox.Location = new Point(130, 76);
            xTextBox.Size = new Size(160, 30);

            Label yLabel = new Label();
            yLabel.Text = "Введіть y:";
            yLabel.Font = new Font("Segoe UI", 10);
            yLabel.Location = new Point(30, 125);
            yLabel.AutoSize = true;

            yTextBox = new TextBox();
            yTextBox.Font = new Font("Segoe UI", 10);
            yTextBox.Location = new Point(130, 121);
            yTextBox.Size = new Size(160, 30);

            calculateButton = new Button();
            calculateButton.Text = "Обчислити";
            calculateButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            calculateButton.Location = new Point(30, 180);
            calculateButton.Size = new Size(130, 38);
            calculateButton.Click += CalculateButton_Click;

            clearButton = new Button();
            clearButton.Text = "Очистити";
            clearButton.Font = new Font("Segoe UI", 10);
            clearButton.Location = new Point(180, 180);
            clearButton.Size = new Size(120, 38);
            clearButton.Click += ClearButton_Click;

            resultTextBox = new TextBox();
            resultTextBox.Font = new Font("Consolas", 10);
            resultTextBox.Location = new Point(30, 245);
            resultTextBox.Size = new Size(560, 140);
            resultTextBox.Multiline = true;
            resultTextBox.ReadOnly = true;
            resultTextBox.ScrollBars = ScrollBars.Vertical;

            Controls.Add(titleLabel);
            Controls.Add(xLabel);
            Controls.Add(xTextBox);
            Controls.Add(yLabel);
            Controls.Add(yTextBox);
            Controls.Add(calculateButton);
            Controls.Add(clearButton);
            Controls.Add(resultTextBox);
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double x = ReadDouble(xTextBox.Text, "x");
                double y = ReadDouble(yTextBox.Text, "y");

                ComplexNumber number = new ComplexNumber(x, y);
                TrigNumber result = ComplexMath.ToTrigForm(number);

                double angleDegrees = result.Angle * 180 / Math.PI;

                StringBuilder text = new StringBuilder();

                text.AppendLine("Алгебраїчна форма:");
                text.AppendLine("z = " + number.X + " + " + number.Y + "i");
                text.AppendLine();

                text.AppendLine("Радіус: " + result.Radius.ToString("F4"));
                text.AppendLine("Кут у радіанах: " + result.Angle.ToString("F4"));
                text.AppendLine("Кут у градусах: " + angleDegrees.ToString("F2"));
                text.AppendLine();

                text.AppendLine("Тригонометрична форма:");
                text.AppendLine("z = " + result.Radius.ToString("F4") +
                                " * (cos(" + result.Angle.ToString("F4") +
                                ") + i * sin(" + result.Angle.ToString("F4") + "))");

                resultTextBox.Text = text.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Невідома помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                calculateButton.Enabled = true;
            }
        }

        private double ReadDouble(string text, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Поле " + fieldName + " не може бути порожнім.");
            }

            double value;

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            if (double.TryParse(text, NumberStyles.Float, new CultureInfo("uk-UA"), out value))
            {
                return value;
            }

            throw new ArgumentException("Поле " + fieldName + " повинно містити число.");
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            xTextBox.Clear();
            yTextBox.Clear();
            resultTextBox.Clear();
            xTextBox.Focus();
        }
    }
}