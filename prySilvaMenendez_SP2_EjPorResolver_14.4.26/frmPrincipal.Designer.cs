namespace prySilvaMenendez_SP2_EjPorResolver_14_4_26
{
    partial class frmPrincipal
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
            this.btnIniciarMigracion = new System.Windows.Forms.Button();
            this.lblInformacion = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // btnIniciarMigracion
            // 
            this.btnIniciarMigracion.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnIniciarMigracion.FlatAppearance.BorderSize = 2;
            this.btnIniciarMigracion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciarMigracion.Location = new System.Drawing.Point(357, 38);
            this.btnIniciarMigracion.Name = "btnIniciarMigracion";
            this.btnIniciarMigracion.Size = new System.Drawing.Size(232, 38);
            this.btnIniciarMigracion.TabIndex = 0;
            this.btnIniciarMigracion.Text = "Iniciar &Migración";
            this.btnIniciarMigracion.UseVisualStyleBackColor = false;
            this.btnIniciarMigracion.Click += new System.EventHandler(this.btnIniciarMigracion_Click);
            // 
            // lblInformacion
            // 
            this.lblInformacion.AutoSize = true;
            this.lblInformacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInformacion.Location = new System.Drawing.Point(39, 72);
            this.lblInformacion.Name = "lblInformacion";
            this.lblInformacion.Size = new System.Drawing.Size(113, 24);
            this.lblInformacion.TabIndex = 1;
            this.lblInformacion.Text = "Información:";
            // 
            // txtLog
            // 
            this.txtLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog.Location = new System.Drawing.Point(44, 98);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(546, 370);
            this.txtLog.TabIndex = 2;
            this.txtLog.Text = "";
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(686, 508);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblInformacion);
            this.Controls.Add(this.btnIniciarMigracion);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Migración de Datos";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIniciarMigracion;
        private System.Windows.Forms.Label lblInformacion;
        private System.Windows.Forms.RichTextBox txtLog;
    }
}

