namespace MemoriaAlBe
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
            groupBox1 = new GroupBox();
            tamX = new TextBox();
            patronx = new DataGridView();
            groupBox2 = new GroupBox();
            tamY = new TextBox();
            patrony = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            showmtrxs = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            input = new DataGridView();
            groupBox5 = new GroupBox();
            outputMax = new DataGridView();
            groupBox6 = new GroupBox();
            outputMin = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)patronx).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)patrony).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)input).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)outputMax).BeginInit();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)outputMin).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tamX);
            groupBox1.Controls.Add(patronx);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 288);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Patron X";
            // 
            // tamX
            // 
            tamX.Location = new Point(6, 234);
            tamX.Name = "tamX";
            tamX.PlaceholderText = "Numero de elementos";
            tamX.Size = new Size(188, 23);
            tamX.TabIndex = 1;
            tamX.TextChanged += textBox1_TextChanged;
            // 
            // patronx
            // 
            patronx.AllowUserToAddRows = false;
            patronx.AllowUserToDeleteRows = false;
            patronx.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patronx.Location = new Point(6, 22);
            patronx.Name = "patronx";
            patronx.Size = new Size(188, 206);
            patronx.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tamY);
            groupBox2.Controls.Add(patrony);
            groupBox2.Location = new Point(232, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 288);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Patron Y";
            // 
            // tamY
            // 
            tamY.Location = new Point(6, 234);
            tamY.Name = "tamY";
            tamY.PlaceholderText = "Numero de elementos";
            tamY.Size = new Size(188, 23);
            tamY.TabIndex = 2;
            tamY.TextChanged += textBox1_TextChanged;
            // 
            // patrony
            // 
            patrony.AllowUserToAddRows = false;
            patrony.AllowUserToDeleteRows = false;
            patrony.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patrony.Location = new Point(6, 22);
            patrony.Name = "patrony";
            patrony.Size = new Size(188, 206);
            patrony.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(18, 306);
            button1.Name = "button1";
            button1.Size = new Size(414, 42);
            button1.TabIndex = 2;
            button1.Text = "Agregar Patron";
            button1.UseVisualStyleBackColor = true;
            button1.Click += onAddPatron;
            // 
            // button2
            // 
            button2.Location = new Point(18, 354);
            button2.Name = "button2";
            button2.Size = new Size(414, 42);
            button2.TabIndex = 3;
            button2.Text = "Reiniciar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += onClear;
            // 
            // showmtrxs
            // 
            showmtrxs.AutoSize = true;
            showmtrxs.Location = new Point(15, 28);
            showmtrxs.Name = "showmtrxs";
            showmtrxs.Size = new Size(0, 15);
            showmtrxs.TabIndex = 4;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(showmtrxs);
            groupBox3.Location = new Point(438, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(531, 228);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Matriz Max y Min";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(input);
            groupBox4.Location = new Point(445, 246);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(168, 192);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "Patron entrada";
            // 
            // input
            // 
            input.AllowUserToAddRows = false;
            input.AllowUserToDeleteRows = false;
            input.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            input.Location = new Point(8, 22);
            input.Name = "input";
            input.Size = new Size(154, 164);
            input.TabIndex = 0;
            input.CellValueChanged += input_CellValueChanged;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(outputMax);
            groupBox5.Location = new Point(627, 246);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(168, 192);
            groupBox5.TabIndex = 7;
            groupBox5.TabStop = false;
            groupBox5.Text = "Patron salida Max";
            // 
            // outputMax
            // 
            outputMax.AllowUserToAddRows = false;
            outputMax.AllowUserToDeleteRows = false;
            outputMax.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            outputMax.Location = new Point(8, 22);
            outputMax.Name = "outputMax";
            outputMax.ReadOnly = true;
            outputMax.Size = new Size(154, 164);
            outputMax.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(outputMin);
            groupBox6.Location = new Point(801, 246);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(168, 192);
            groupBox6.TabIndex = 8;
            groupBox6.TabStop = false;
            groupBox6.Text = "Patron salida Min";
            // 
            // outputMin
            // 
            outputMin.AllowUserToAddRows = false;
            outputMin.AllowUserToDeleteRows = false;
            outputMin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            outputMin.Location = new Point(8, 22);
            outputMin.Name = "outputMin";
            outputMin.ReadOnly = true;
            outputMin.Size = new Size(154, 164);
            outputMin.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 450);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)patronx).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)patrony).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)input).EndInit();
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outputMax).EndInit();
            groupBox6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outputMin).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView patronx;
        private GroupBox groupBox2;
        private DataGridView patrony;
        private TextBox tamX;
        private TextBox tamY;
        private Button button1;
        private Button button2;
        private Label showmtrxs;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private DataGridView input;
        private GroupBox groupBox5;
        private DataGridView outputMax;
        private GroupBox groupBox6;
        private DataGridView outputMin;
    }
}
