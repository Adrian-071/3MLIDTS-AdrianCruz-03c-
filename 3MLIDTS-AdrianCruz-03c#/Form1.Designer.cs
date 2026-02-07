namespace _3MLIDTS_AdrianCruz_03c_
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblKelvin = new System.Windows.Forms.Label();
            this.lblCelcius = new System.Windows.Forms.Label();
            this.lblFarenheith = new System.Windows.Forms.Label();
            this.txtKelvin = new System.Windows.Forms.TextBox();
            this.txtCelcius = new System.Windows.Forms.TextBox();
            this.txtFarenheith = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbCelcius = new System.Windows.Forms.RadioButton();
            this.rbFarenheith = new System.Windows.Forms.RadioButton();
            this.rbKelvin = new System.Windows.Forms.RadioButton();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblKelvin
            // 
            this.lblKelvin.AutoSize = true;
            this.lblKelvin.Location = new System.Drawing.Point(70, 325);
            this.lblKelvin.Name = "lblKelvin";
            this.lblKelvin.Size = new System.Drawing.Size(148, 13);
            this.lblKelvin.TabIndex = 0;
            this.lblKelvin.Text = "TEMPERATURA EN KELVIN";
            // 
            // lblCelcius
            // 
            this.lblCelcius.AutoSize = true;
            this.lblCelcius.Location = new System.Drawing.Point(70, 229);
            this.lblCelcius.Name = "lblCelcius";
            this.lblCelcius.Size = new System.Drawing.Size(155, 13);
            this.lblCelcius.TabIndex = 1;
            this.lblCelcius.Text = "TEMPERATURA EN CELCIUS";
            // 
            // lblFarenheith
            // 
            this.lblFarenheith.AutoSize = true;
            this.lblFarenheith.Location = new System.Drawing.Point(70, 280);
            this.lblFarenheith.Name = "lblFarenheith";
            this.lblFarenheith.Size = new System.Drawing.Size(179, 13);
            this.lblFarenheith.TabIndex = 2;
            this.lblFarenheith.Text = "TEMPERATURA EN FARENHEITH";
            // 
            // txtKelvin
            // 
            this.txtKelvin.Location = new System.Drawing.Point(329, 334);
            this.txtKelvin.Name = "txtKelvin";
            this.txtKelvin.Size = new System.Drawing.Size(193, 20);
            this.txtKelvin.TabIndex = 3;
            // 
            // txtCelcius
            // 
            this.txtCelcius.Location = new System.Drawing.Point(329, 222);
            this.txtCelcius.Name = "txtCelcius";
            this.txtCelcius.Size = new System.Drawing.Size(193, 20);
            this.txtCelcius.TabIndex = 4;
            // 
            // txtFarenheith
            // 
            this.txtFarenheith.Location = new System.Drawing.Point(329, 273);
            this.txtFarenheith.Name = "txtFarenheith";
            this.txtFarenheith.Size = new System.Drawing.Size(193, 20);
            this.txtFarenheith.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.rbKelvin);
            this.groupBox1.Controls.Add(this.rbFarenheith);
            this.groupBox1.Controls.Add(this.rbCelcius);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(49, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(543, 111);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "INGRESE LA TEMPERATURA A CALCULAR";
            // 
            // rbCelcius
            // 
            this.rbCelcius.AutoSize = true;
            this.rbCelcius.Location = new System.Drawing.Point(35, 40);
            this.rbCelcius.Name = "rbCelcius";
            this.rbCelcius.Size = new System.Drawing.Size(113, 28);
            this.rbCelcius.TabIndex = 7;
            this.rbCelcius.TabStop = true;
            this.rbCelcius.Text = "CELCIUS";
            this.rbCelcius.UseVisualStyleBackColor = true;
            // 
            // rbFarenheith
            // 
            this.rbFarenheith.AutoSize = true;
            this.rbFarenheith.Location = new System.Drawing.Point(197, 47);
            this.rbFarenheith.Name = "rbFarenheith";
            this.rbFarenheith.Size = new System.Drawing.Size(160, 28);
            this.rbFarenheith.TabIndex = 8;
            this.rbFarenheith.TabStop = true;
            this.rbFarenheith.Text = "FARENHEITH";
            this.rbFarenheith.UseVisualStyleBackColor = true;
            // 
            // rbKelvin
            // 
            this.rbKelvin.AutoSize = true;
            this.rbKelvin.Location = new System.Drawing.Point(379, 47);
            this.rbKelvin.Name = "rbKelvin";
            this.rbKelvin.Size = new System.Drawing.Size(100, 28);
            this.rbKelvin.TabIndex = 9;
            this.rbKelvin.TabStop = true;
            this.rbKelvin.Text = "KELVIN";
            this.rbKelvin.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(279, 376);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 7;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(517, 385);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 23);
            this.btnBorrar.TabIndex = 8;
            this.btnBorrar.Text = "BORRAR";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtFarenheith);
            this.Controls.Add(this.txtCelcius);
            this.Controls.Add(this.txtKelvin);
            this.Controls.Add(this.lblFarenheith);
            this.Controls.Add(this.lblCelcius);
            this.Controls.Add(this.lblKelvin);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKelvin;
        private System.Windows.Forms.Label lblCelcius;
        private System.Windows.Forms.Label lblFarenheith;
        private System.Windows.Forms.TextBox txtKelvin;
        private System.Windows.Forms.TextBox txtCelcius;
        private System.Windows.Forms.TextBox txtFarenheith;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbKelvin;
        private System.Windows.Forms.RadioButton rbFarenheith;
        private System.Windows.Forms.RadioButton rbCelcius;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnBorrar;
    }
}

