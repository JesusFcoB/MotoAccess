namespace Formulario1
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gBTop = new System.Windows.Forms.GroupBox();
            this.grBFechaUbicacion = new System.Windows.Forms.GroupBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.pBLogo = new System.Windows.Forms.PictureBox();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnPromociones = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnCotizaciones = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnInicio = new System.Windows.Forms.Button();
            this.btnVentas = new System.Windows.Forms.Button();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnUltimasVentas = new System.Windows.Forms.Button();
            this.grBOtrasOpciones = new System.Windows.Forms.GroupBox();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnAyuda = new System.Windows.Forms.Button();
            this.lblBienv = new System.Windows.Forms.Label();
            this.grBOpciones = new System.Windows.Forms.GroupBox();
            this.lblCuenta = new System.Windows.Forms.Label();
            this.btnPerfil = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pBMotosonora = new System.Windows.Forms.PictureBox();
            this.grBBienvenida = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gBTop.SuspendLayout();
            this.grBFechaUbicacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBLogo)).BeginInit();
            this.grBOtrasOpciones.SuspendLayout();
            this.grBOpciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBMotosonora)).BeginInit();
            this.grBBienvenida.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gBTop
            // 
            this.gBTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gBTop.BackColor = System.Drawing.Color.Red;
            this.gBTop.Controls.Add(this.grBFechaUbicacion);
            this.gBTop.Controls.Add(this.pBLogo);
            this.gBTop.Controls.Add(this.btnClientes);
            this.gBTop.Controls.Add(this.btnPromociones);
            this.gBTop.Controls.Add(this.btnUsuarios);
            this.gBTop.Controls.Add(this.btnCotizaciones);
            this.gBTop.Controls.Add(this.btnProductos);
            this.gBTop.Controls.Add(this.btnInicio);
            this.gBTop.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gBTop.Font = new System.Drawing.Font("Microsoft Sans Serif", 2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gBTop.Location = new System.Drawing.Point(0, 2);
            this.gBTop.Name = "gBTop";
            this.gBTop.Size = new System.Drawing.Size(854, 90);
            this.gBTop.TabIndex = 1;
            this.gBTop.TabStop = false;
            this.gBTop.Enter += new System.EventHandler(this.gBTop_Enter);
            // 
            // grBFechaUbicacion
            // 
            this.grBFechaUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grBFechaUbicacion.Controls.Add(this.lblFecha);
            this.grBFechaUbicacion.Controls.Add(this.lblUbicacion);
            this.grBFechaUbicacion.Controls.Add(this.lblHora);
            this.grBFechaUbicacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grBFechaUbicacion.Location = new System.Drawing.Point(484, 0);
            this.grBFechaUbicacion.Name = "grBFechaUbicacion";
            this.grBFechaUbicacion.Size = new System.Drawing.Size(226, 90);
            this.grBFechaUbicacion.TabIndex = 14;
            this.grBFechaUbicacion.TabStop = false;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(75, 7);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(46, 13);
            this.lblFecha.TabIndex = 11;
            this.lblFecha.Text = "Fecha:";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.Location = new System.Drawing.Point(61, 32);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(159, 55);
            this.lblUbicacion.TabIndex = 13;
            this.lblUbicacion.Text = "Ubicacion: ";
            this.lblUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.Location = new System.Drawing.Point(156, 19);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(38, 13);
            this.lblHora.TabIndex = 12;
            this.lblHora.Text = "Hora:";
            // 
            // pBLogo
            // 
            this.pBLogo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pBLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pBLogo.Image = global::Formulario1.Properties.Resources.motosonoralogo1;
            this.pBLogo.Location = new System.Drawing.Point(716, 0);
            this.pBLogo.Name = "pBLogo";
            this.pBLogo.Size = new System.Drawing.Size(138, 90);
            this.pBLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBLogo.TabIndex = 9;
            this.pBLogo.TabStop = false;
            this.pBLogo.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // btnClientes
            // 
            this.btnClientes.BackColor = System.Drawing.Color.Red;
            this.btnClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClientes.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnClientes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnClientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClientes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClientes.Location = new System.Drawing.Point(404, 0);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(90, 94);
            this.btnClientes.TabIndex = 8;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnPromociones
            // 
            this.btnPromociones.BackColor = System.Drawing.Color.Red;
            this.btnPromociones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPromociones.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnPromociones.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnPromociones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnPromociones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPromociones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPromociones.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPromociones.Location = new System.Drawing.Point(318, 0);
            this.btnPromociones.Name = "btnPromociones";
            this.btnPromociones.Size = new System.Drawing.Size(90, 94);
            this.btnPromociones.TabIndex = 7;
            this.btnPromociones.Text = "Promociones";
            this.btnPromociones.UseVisualStyleBackColor = false;
            this.btnPromociones.Click += new System.EventHandler(this.btnPromociones_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.Red;
            this.btnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarios.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnUsuarios.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnUsuarios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsuarios.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUsuarios.Location = new System.Drawing.Point(234, 0);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(90, 94);
            this.btnUsuarios.TabIndex = 6;
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = false;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnCotizaciones
            // 
            this.btnCotizaciones.BackColor = System.Drawing.Color.Red;
            this.btnCotizaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCotizaciones.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnCotizaciones.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnCotizaciones.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnCotizaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCotizaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCotizaciones.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCotizaciones.Location = new System.Drawing.Point(149, 0);
            this.btnCotizaciones.Name = "btnCotizaciones";
            this.btnCotizaciones.Size = new System.Drawing.Size(90, 94);
            this.btnCotizaciones.TabIndex = 5;
            this.btnCotizaciones.Text = "Cotizaciones";
            this.btnCotizaciones.UseVisualStyleBackColor = false;
            this.btnCotizaciones.Click += new System.EventHandler(this.btnCotizaciones_Click);
            // 
            // btnProductos
            // 
            this.btnProductos.BackColor = System.Drawing.Color.Red;
            this.btnProductos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProductos.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnProductos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnProductos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductos.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnProductos.Location = new System.Drawing.Point(70, 0);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(84, 94);
            this.btnProductos.TabIndex = 4;
            this.btnProductos.Text = "Productos";
            this.btnProductos.UseVisualStyleBackColor = false;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
            // 
            // btnInicio
            // 
            this.btnInicio.BackColor = System.Drawing.Color.Red;
            this.btnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInicio.Enabled = false;
            this.btnInicio.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnInicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnInicio.Location = new System.Drawing.Point(0, 0);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(76, 94);
            this.btnInicio.TabIndex = 3;
            this.btnInicio.Text = "Inicio";
            this.btnInicio.UseVisualStyleBackColor = false;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            // 
            // btnVentas
            // 
            this.btnVentas.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnVentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVentas.FlatAppearance.BorderSize = 0;
            this.btnVentas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnVentas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVentas.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnVentas.Location = new System.Drawing.Point(0, 73);
            this.btnVentas.Name = "btnVentas";
            this.btnVentas.Size = new System.Drawing.Size(177, 76);
            this.btnVentas.TabIndex = 2;
            this.btnVentas.Text = "Ventas";
            this.btnVentas.UseVisualStyleBackColor = false;
            this.btnVentas.Click += new System.EventHandler(this.btnVentas_Click);
            // 
            // btnResumen
            // 
            this.btnResumen.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnResumen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResumen.FlatAppearance.BorderSize = 0;
            this.btnResumen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnResumen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnResumen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResumen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResumen.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnResumen.Location = new System.Drawing.Point(0, 143);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(177, 76);
            this.btnResumen.TabIndex = 3;
            this.btnResumen.Text = "Resumen";
            this.btnResumen.UseVisualStyleBackColor = false;
            // 
            // btnStock
            // 
            this.btnStock.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStock.FlatAppearance.BorderSize = 0;
            this.btnStock.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStock.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnStock.Location = new System.Drawing.Point(0, 213);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(177, 76);
            this.btnStock.TabIndex = 3;
            this.btnStock.Text = "Stock";
            this.btnStock.UseVisualStyleBackColor = false;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnUltimasVentas
            // 
            this.btnUltimasVentas.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUltimasVentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUltimasVentas.FlatAppearance.BorderSize = 0;
            this.btnUltimasVentas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnUltimasVentas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnUltimasVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUltimasVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUltimasVentas.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUltimasVentas.Location = new System.Drawing.Point(0, 288);
            this.btnUltimasVentas.Name = "btnUltimasVentas";
            this.btnUltimasVentas.Size = new System.Drawing.Size(177, 76);
            this.btnUltimasVentas.TabIndex = 3;
            this.btnUltimasVentas.Text = "Ultimas Ventas";
            this.btnUltimasVentas.UseVisualStyleBackColor = false;
            // 
            // grBOtrasOpciones
            // 
            this.grBOtrasOpciones.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grBOtrasOpciones.Controls.Add(this.btnConfiguracion);
            this.grBOtrasOpciones.Controls.Add(this.btnCerrarSesion);
            this.grBOtrasOpciones.Controls.Add(this.btnAyuda);
            this.grBOtrasOpciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.grBOtrasOpciones.Location = new System.Drawing.Point(0, 468);
            this.grBOtrasOpciones.Name = "grBOtrasOpciones";
            this.grBOtrasOpciones.Size = new System.Drawing.Size(127, 150);
            this.grBOtrasOpciones.TabIndex = 7;
            this.grBOtrasOpciones.TabStop = false;
            // 
            // btnConfiguracion
            // 
            this.btnConfiguracion.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnConfiguracion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnConfiguracion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguracion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnConfiguracion.Image = global::Formulario1.Properties.Resources.conf;
            this.btnConfiguracion.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfiguracion.Location = new System.Drawing.Point(0, 0);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(127, 57);
            this.btnConfiguracion.TabIndex = 0;
            this.btnConfiguracion.Text = "Configuracion";
            this.btnConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCerrarSesion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnCerrarSesion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarSesion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCerrarSesion.Location = new System.Drawing.Point(0, 93);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(127, 57);
            this.btnCerrarSesion.TabIndex = 9;
            this.btnCerrarSesion.Text = "Cerrar Sesion";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnAyuda
            // 
            this.btnAyuda.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAyuda.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnAyuda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAyuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAyuda.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAyuda.Location = new System.Drawing.Point(0, 52);
            this.btnAyuda.Name = "btnAyuda";
            this.btnAyuda.Size = new System.Drawing.Size(127, 44);
            this.btnAyuda.TabIndex = 9;
            this.btnAyuda.Text = "Ayuda";
            this.btnAyuda.UseVisualStyleBackColor = false;
            // 
            // lblBienv
            // 
            this.lblBienv.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBienv.AutoSize = true;
            this.lblBienv.Font = new System.Drawing.Font("Rockwell Condensed", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienv.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblBienv.Location = new System.Drawing.Point(0, 246);
            this.lblBienv.Margin = new System.Windows.Forms.Padding(0);
            this.lblBienv.Name = "lblBienv";
            this.lblBienv.Size = new System.Drawing.Size(387, 20);
            this.lblBienv.TabIndex = 8;
            this.lblBienv.Text = "BIENVENIDO";
            this.lblBienv.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // grBOpciones
            // 
            this.grBOpciones.Controls.Add(this.lblCuenta);
            this.grBOpciones.Controls.Add(this.btnPerfil);
            this.grBOpciones.Controls.Add(this.btnVentas);
            this.grBOpciones.Controls.Add(this.btnUltimasVentas);
            this.grBOpciones.Controls.Add(this.btnResumen);
            this.grBOpciones.Controls.Add(this.btnStock);
            this.grBOpciones.Location = new System.Drawing.Point(0, 98);
            this.grBOpciones.Name = "grBOpciones";
            this.grBOpciones.Size = new System.Drawing.Size(178, 366);
            this.grBOpciones.TabIndex = 10;
            this.grBOpciones.TabStop = false;
            // 
            // lblCuenta
            // 
            this.lblCuenta.AutoEllipsis = true;
            this.lblCuenta.AutoSize = true;
            this.lblCuenta.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblCuenta.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCuenta.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblCuenta.Location = new System.Drawing.Point(72, 27);
            this.lblCuenta.Name = "lblCuenta";
            this.lblCuenta.Size = new System.Drawing.Size(55, 16);
            this.lblCuenta.TabIndex = 4;
            this.lblCuenta.Text = "[Cuenta]";
            this.lblCuenta.Click += new System.EventHandler(this.lblCuenta_Click);
            // 
            // btnPerfil
            // 
            this.btnPerfil.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPerfil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPerfil.FlatAppearance.BorderSize = 0;
            this.btnPerfil.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnPerfil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPerfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPerfil.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPerfil.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnPerfil.Image = global::Formulario1.Properties.Resources.perfil;
            this.btnPerfil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPerfil.Location = new System.Drawing.Point(0, 0);
            this.btnPerfil.Name = "btnPerfil";
            this.btnPerfil.Size = new System.Drawing.Size(177, 76);
            this.btnPerfil.TabIndex = 1;
            this.btnPerfil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPerfil.UseVisualStyleBackColor = false;
            this.btnPerfil.Click += new System.EventHandler(this.btnPerfil_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pBMotosonora
            // 
            this.pBMotosonora.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pBMotosonora.Image = global::Formulario1.Properties.Resources.logoMotosonora2;
            this.pBMotosonora.Location = new System.Drawing.Point(0, 0);
            this.pBMotosonora.Margin = new System.Windows.Forms.Padding(0);
            this.pBMotosonora.Name = "pBMotosonora";
            this.pBMotosonora.Size = new System.Drawing.Size(387, 240);
            this.pBMotosonora.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBMotosonora.TabIndex = 0;
            this.pBMotosonora.TabStop = false;
            this.pBMotosonora.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // grBBienvenida
            // 
            this.grBBienvenida.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grBBienvenida.Controls.Add(this.tableLayoutPanel1);
            this.grBBienvenida.Location = new System.Drawing.Point(267, 102);
            this.grBBienvenida.Margin = new System.Windows.Forms.Padding(0);
            this.grBBienvenida.Name = "grBBienvenida";
            this.grBBienvenida.Size = new System.Drawing.Size(393, 285);
            this.grBBienvenida.TabIndex = 11;
            this.grBBienvenida.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.pBMotosonora, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblBienv, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(387, 266);
            this.tableLayoutPanel1.TabIndex = 12;
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(854, 690);
            this.Controls.Add(this.grBBienvenida);
            this.Controls.Add(this.grBOpciones);
            this.Controls.Add(this.grBOtrasOpciones);
            this.Controls.Add(this.gBTop);
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormMenu";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.gBTop.ResumeLayout(false);
            this.grBFechaUbicacion.ResumeLayout(false);
            this.grBFechaUbicacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBLogo)).EndInit();
            this.grBOtrasOpciones.ResumeLayout(false);
            this.grBOpciones.ResumeLayout(false);
            this.grBOpciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBMotosonora)).EndInit();
            this.grBBienvenida.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pBMotosonora;
        private System.Windows.Forms.GroupBox gBTop;
        private System.Windows.Forms.Button btnVentas;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnUltimasVentas;
        private System.Windows.Forms.Button btnPerfil;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnCotizaciones;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnPromociones;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.PictureBox pBLogo;
        private System.Windows.Forms.GroupBox grBOtrasOpciones;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Label lblBienv;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnAyuda;
        private System.Windows.Forms.GroupBox grBOpciones;
        private System.Windows.Forms.Label lblCuenta;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.GroupBox grBFechaUbicacion;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox grBBienvenida;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}