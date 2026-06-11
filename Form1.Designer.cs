namespace FORMATIVA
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
            cboTransporte = new ComboBox();
            nudDias = new NumericUpDown();
            chkAlmuerzo = new CheckBox();
            btnCalcular = new Button();
            progressBarGasto = new ProgressBar();
            txtPresupuesto = new TextBox();
            lblResultado = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // cboTransporte
            // 
            cboTransporte.FormattingEnabled = true;
            cboTransporte.Location = new Point(404, 98);
            cboTransporte.Name = "cboTransporte";
            cboTransporte.Size = new Size(121, 28);
            cboTransporte.TabIndex = 0;
            cboTransporte.SelectedIndexChanged += cboTransporte_SelectedIndexChanged;
            // 
            // nudDias
            // 
            nudDias.Location = new Point(404, 153);
            nudDias.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            nudDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(120, 27);
            nudDias.TabIndex = 1;
            nudDias.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkAlmuerzo
            // 
            chkAlmuerzo.AutoSize = true;
            chkAlmuerzo.Location = new Point(264, 279);
            chkAlmuerzo.Name = "chkAlmuerzo";
            chkAlmuerzo.Size = new Size(240, 24);
            chkAlmuerzo.TabIndex = 2;
            chkAlmuerzo.Text = "¿Almuerza en el casino del CFT?";
            chkAlmuerzo.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(327, 344);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 27);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // progressBarGasto
            // 
            progressBarGasto.Location = new Point(312, 395);
            progressBarGasto.Name = "progressBarGasto";
            progressBarGasto.Size = new Size(100, 23);
            progressBarGasto.TabIndex = 4;
            // 
            // txtPresupuesto
            // 
            txtPresupuesto.Location = new Point(404, 204);
            txtPresupuesto.Name = "txtPresupuesto";
            txtPresupuesto.Size = new Size(100, 27);
            txtPresupuesto.TabIndex = 5;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(560, 360);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 20);
            lblResultado.TabIndex = 6;
            lblResultado.Click += lblResultado_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 98);
            label1.Name = "label1";
            label1.Size = new Size(150, 20);
            label1.TabIndex = 7;
            label1.Text = "seleccione transporte";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 153);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 8;
            label2.Text = "numero de dias";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 207);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 9;
            label3.Text = "Presupuesto";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResultado);
            Controls.Add(txtPresupuesto);
            Controls.Add(progressBarGasto);
            Controls.Add(btnCalcular);
            Controls.Add(chkAlmuerzo);
            Controls.Add(nudDias);
            Controls.Add(cboTransporte);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboTransporte;
        private NumericUpDown nudDias;
        private CheckBox chkAlmuerzo;
        private Button btnCalcular;
        private ProgressBar progressBarGasto;
        private TextBox txtPresupuesto;
        private Label lblResultado;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
