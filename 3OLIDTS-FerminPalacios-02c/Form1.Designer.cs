namespace _3OLIDTS_FerminPalacios_02c
{
    partial class tb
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
            this.btmAceptar = new System.Windows.Forms.Button();
            this.tbmCanacelar = new System.Windows.Forms.Button();
            this.lbNombre = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btmAceptar
            // 
            this.btmAceptar.Location = new System.Drawing.Point(40, 96);
            this.btmAceptar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btmAceptar.Name = "btmAceptar";
            this.btmAceptar.Size = new System.Drawing.Size(86, 54);
            this.btmAceptar.TabIndex = 0;
            this.btmAceptar.Text = "Aceptar";
            this.btmAceptar.UseVisualStyleBackColor = true;
            this.btmAceptar.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbmCanacelar
            // 
            this.tbmCanacelar.Location = new System.Drawing.Point(169, 101);
            this.tbmCanacelar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbmCanacelar.Name = "tbmCanacelar";
            this.tbmCanacelar.Size = new System.Drawing.Size(98, 49);
            this.tbmCanacelar.TabIndex = 1;
            this.tbmCanacelar.Text = "Cancelar";
            this.tbmCanacelar.UseVisualStyleBackColor = true;
            this.tbmCanacelar.Click += new System.EventHandler(this.button2_Click);
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(48, 43);
            this.lbNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(43, 12);
            this.lbNombre.TabIndex = 2;
            this.lbNombre.Text = "Nombre: ";
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(110, 38);
            this.tbNombre.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(200, 17);
            this.tbNombre.TabIndex = 3;
            this.tbNombre.Text = "Ej.Fermin Palacios ";
            this.tbNombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // tb
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(5F, 9F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3OLIDTS_FerminPalacios_02c.Properties.Resources.images;
            this.ClientSize = new System.Drawing.Size(382, 203);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.tbmCanacelar);
            this.Controls.Add(this.btmAceptar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "tb";
            this.Text = "Practica 02";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btmAceptar;
        private System.Windows.Forms.Button tbmCanacelar;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.TextBox tbNombre;
    }
}

