namespace LabWork20
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblResult;

        private System.Windows.Forms.TextBox txtH1, txtM1, txtS1;
        private System.Windows.Forms.TextBox txtH2, txtM2, txtS2;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            lblStart = new System.Windows.Forms.Label();
            lblStart.Text = "Початок (г:х:с)";
            lblStart.Location = new System.Drawing.Point(20, 10);
            lblStart.AutoSize = true;

            txtH1 = new System.Windows.Forms.TextBox();
            txtH1.Location = new System.Drawing.Point(20, 30);
            txtH1.Size = new System.Drawing.Size(40, 23);

            txtM1 = new System.Windows.Forms.TextBox();
            txtM1.Location = new System.Drawing.Point(70, 30);
            txtM1.Size = new System.Drawing.Size(40, 23);

            txtS1 = new System.Windows.Forms.TextBox();
            txtS1.Location = new System.Drawing.Point(120, 30);
            txtS1.Size = new System.Drawing.Size(40, 23);

            lblEnd = new System.Windows.Forms.Label();
            lblEnd.Text = "Кінець (г:х:с)";
            lblEnd.Location = new System.Drawing.Point(20, 60);
            lblEnd.AutoSize = true;

            txtH2 = new System.Windows.Forms.TextBox();
            txtH2.Location = new System.Drawing.Point(20, 80);
            txtH2.Size = new System.Drawing.Size(40, 23);

            txtM2 = new System.Windows.Forms.TextBox();
            txtM2.Location = new System.Drawing.Point(70, 80);
            txtM2.Size = new System.Drawing.Size(40, 23);

            txtS2 = new System.Windows.Forms.TextBox();
            txtS2.Location = new System.Drawing.Point(120, 80);
            txtS2.Size = new System.Drawing.Size(40, 23);

            btnCalculate = new System.Windows.Forms.Button();
            btnCalculate.Text = "Обчислити";
            btnCalculate.Location = new System.Drawing.Point(20, 120);
            btnCalculate.Size = new System.Drawing.Size(100, 30);
            btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            btnClear = new System.Windows.Forms.Button();
            btnClear.Text = "Очистити";
            btnClear.Location = new System.Drawing.Point(130, 120);
            btnClear.Size = new System.Drawing.Size(100, 30);
            btnClear.Click += new System.EventHandler(this.btnClear_Click);

            lblResult = new System.Windows.Forms.Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new System.Drawing.Point(20, 170);
            lblResult.AutoSize = true;

            this.ClientSize = new System.Drawing.Size(260, 220);
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblStart, txtH1, txtM1, txtS1,
                lblEnd, txtH2, txtM2, txtS2,
                btnCalculate, btnClear,
                lblResult
            });

            this.Text = "Тривалість розмови";
            this.ResumeLayout(false);
        }
    }
}