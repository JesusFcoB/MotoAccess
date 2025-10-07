namespace Login
{
    partial class FormVentanaUsuarios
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
            this.btnPromo = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnCotizaciones = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.btnInicio = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.grBBuscar = new System.Windows.Forms.GroupBox();
            this.txtBuscar = new System.Windows.Forms.Label();
            this.txtBuscarUsuario = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grBInfo = new System.Windows.Forms.GroupBox();
            this.grBPermisos = new System.Windows.Forms.GroupBox();
            this.chkUsuarios = new System.Windows.Forms.CheckBox();
            this.lblPermisos = new System.Windows.Forms.Label();
            this.chkVentas = new System.Windows.Forms.CheckBox();
            this.chkProductos = new System.Windows.Forms.CheckBox();
            this.chkClientes = new System.Windows.Forms.CheckBox();
            this.chkPromociones = new System.Windows.Forms.CheckBox();
            this.chkCotizaciones = new System.Windows.Forms.CheckBox();
            this.chkStock = new System.Windows.Forms.CheckBox();
            this.grBRoles = new System.Windows.Forms.GroupBox();
            this.lblRoles = new System.Windows.Forms.Label();
            this.rdbAdministrador = new System.Windows.Forms.RadioButton();
            this.rdbVendedor = new System.Windows.Forms.RadioButton();
            this.rdbDistribuidor = new System.Windows.Forms.RadioButton();
            this.rdbAlmacen = new System.Windows.Forms.RadioButton();
            this.lblNombreU = new System.Windows.Forms.Label();
            this.txtNombreU = new System.Windows.Forms.TextBox();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblInfoUsuario = new System.Windows.Forms.Label();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTotalUsuarios = new System.Windows.Forms.Label();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gBTop.SuspendLayout();
            this.grBFechaUbicacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grBBuscar.SuspendLayout();
            this.grBInfo.SuspendLayout();
            this.grBPermisos.SuspendLayout();
            this.grBRoles.SuspendLayout();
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
            this.gBTop.Controls.Add(this.btnPromo);
            this.gBTop.Controls.Add(this.btnUsuarios);
            this.gBTop.Controls.Add(this.btnCotizaciones);
            this.gBTop.Controls.Add(this.btnProductos);
            this.gBTop.Controls.Add(this.btnInicio);
            this.gBTop.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gBTop.Font = new System.Drawing.Font("Microsoft Sans Serif", 2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gBTop.Location = new System.Drawing.Point(3, 3);
            this.gBTop.Name = "gBTop";
            this.gBTop.Size = new System.Drawing.Size(809, 90);
            this.gBTop.TabIndex = 15;
            this.gBTop.TabStop = false;
            // 
            // grBFechaUbicacion
            // 
            this.grBFechaUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grBFechaUbicacion.Controls.Add(this.lblFecha);
            this.grBFechaUbicacion.Controls.Add(this.lblUbicacion);
            this.grBFechaUbicacion.Controls.Add(this.lblHora);
            this.grBFechaUbicacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grBFechaUbicacion.Location = new System.Drawing.Point(492, 0);
            this.grBFechaUbicacion.Name = "grBFechaUbicacion";
            this.grBFechaUbicacion.Size = new System.Drawing.Size(174, 94);
            this.grBFechaUbicacion.TabIndex = 25;
            this.grBFechaUbicacion.TabStop = false;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblFecha.Location = new System.Drawing.Point(24, 7);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(46, 13);
            this.lblFecha.TabIndex = 11;
            this.lblFecha.Text = "Fecha:";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblUbicacion.Location = new System.Drawing.Point(2, 33);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(166, 57);
            this.lblUbicacion.TabIndex = 13;
            this.lblUbicacion.Text = "Ubicacion: ";
            this.lblUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblHora.Location = new System.Drawing.Point(96, 20);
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
            this.pBLogo.Location = new System.Drawing.Point(671, 0);
            this.pBLogo.Name = "pBLogo";
            this.pBLogo.Size = new System.Drawing.Size(138, 90);
            this.pBLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBLogo.TabIndex = 10;
            this.pBLogo.TabStop = false;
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
            // btnPromo
            // 
            this.btnPromo.BackColor = System.Drawing.Color.Red;
            this.btnPromo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPromo.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnPromo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightCoral;
            this.btnPromo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnPromo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPromo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPromo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPromo.Location = new System.Drawing.Point(318, 0);
            this.btnPromo.Name = "btnPromo";
            this.btnPromo.Size = new System.Drawing.Size(90, 94);
            this.btnPromo.TabIndex = 7;
            this.btnPromo.Text = "Promociones";
            this.btnPromo.UseVisualStyleBackColor = false;
            this.btnPromo.Click += new System.EventHandler(this.btnPromo_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.Red;
            this.btnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarios.Enabled = false;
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
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(39, 173);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(667, 157);
            this.dataGridView1.TabIndex = 16;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyUp);
            // 
            // grBBuscar
            // 
            this.grBBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grBBuscar.Controls.Add(this.txtBuscar);
            this.grBBuscar.Controls.Add(this.txtBuscarUsuario);
            this.grBBuscar.Location = new System.Drawing.Point(39, 135);
            this.grBBuscar.Name = "grBBuscar";
            this.grBBuscar.Size = new System.Drawing.Size(288, 32);
            this.grBBuscar.TabIndex = 20;
            this.grBBuscar.TabStop = false;
            // 
            // txtBuscar
            // 
            this.txtBuscar.AutoSize = true;
            this.txtBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(15, 8);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(65, 20);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.Text = "Buscar";
            // 
            // txtBuscarUsuario
            // 
            this.txtBuscarUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarUsuario.Location = new System.Drawing.Point(103, 10);
            this.txtBuscarUsuario.Name = "txtBuscarUsuario";
            this.txtBuscarUsuario.Size = new System.Drawing.Size(179, 20);
            this.txtBuscarUsuario.TabIndex = 0;
            this.txtBuscarUsuario.TextChanged += new System.EventHandler(this.txtBuscarUsuario_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 24);
            this.label1.TabIndex = 21;
            this.label1.Text = "Gestión de usuarios";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // grBInfo
            // 
            this.grBInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grBInfo.Controls.Add(this.grBPermisos);
            this.grBInfo.Controls.Add(this.grBRoles);
            this.grBInfo.Controls.Add(this.lblNombreU);
            this.grBInfo.Controls.Add(this.txtNombreU);
            this.grBInfo.Controls.Add(this.lblContraseña);
            this.grBInfo.Controls.Add(this.lblEmail);
            this.grBInfo.Controls.Add(this.lblInfoUsuario);
            this.grBInfo.Controls.Add(this.txtContraseña);
            this.grBInfo.Controls.Add(this.txtEmail);
            this.grBInfo.Location = new System.Drawing.Point(116, 336);
            this.grBInfo.Name = "grBInfo";
            this.grBInfo.Size = new System.Drawing.Size(449, 289);
            this.grBInfo.TabIndex = 22;
            this.grBInfo.TabStop = false;
            // 
            // grBPermisos
            // 
            this.grBPermisos.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.grBPermisos.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grBPermisos.Controls.Add(this.chkUsuarios);
            this.grBPermisos.Controls.Add(this.lblPermisos);
            this.grBPermisos.Controls.Add(this.chkVentas);
            this.grBPermisos.Controls.Add(this.chkProductos);
            this.grBPermisos.Controls.Add(this.chkClientes);
            this.grBPermisos.Controls.Add(this.chkPromociones);
            this.grBPermisos.Controls.Add(this.chkCotizaciones);
            this.grBPermisos.Controls.Add(this.chkStock);
            this.grBPermisos.Location = new System.Drawing.Point(268, 39);
            this.grBPermisos.Name = "grBPermisos";
            this.grBPermisos.Size = new System.Drawing.Size(175, 188);
            this.grBPermisos.TabIndex = 28;
            this.grBPermisos.TabStop = false;
            // 
            // chkUsuarios
            // 
            this.chkUsuarios.AutoSize = true;
            this.chkUsuarios.Location = new System.Drawing.Point(42, 140);
            this.chkUsuarios.Name = "chkUsuarios";
            this.chkUsuarios.Size = new System.Drawing.Size(121, 17);
            this.chkUsuarios.TabIndex = 20;
            this.chkUsuarios.Text = "Gestion de Usuarios";
            this.chkUsuarios.UseVisualStyleBackColor = true;
            this.chkUsuarios.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // lblPermisos
            // 
            this.lblPermisos.AutoSize = true;
            this.lblPermisos.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPermisos.Location = new System.Drawing.Point(26, 0);
            this.lblPermisos.Name = "lblPermisos";
            this.lblPermisos.Size = new System.Drawing.Size(78, 16);
            this.lblPermisos.TabIndex = 11;
            this.lblPermisos.Text = "Permisos:";
            this.lblPermisos.Click += new System.EventHandler(this.lblPermisos_Click);
            // 
            // chkVentas
            // 
            this.chkVentas.AutoSize = true;
            this.chkVentas.Location = new System.Drawing.Point(42, 42);
            this.chkVentas.Name = "chkVentas";
            this.chkVentas.Size = new System.Drawing.Size(59, 17);
            this.chkVentas.TabIndex = 14;
            this.chkVentas.Text = "Ventas";
            this.chkVentas.UseVisualStyleBackColor = true;
            this.chkVentas.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // chkProductos
            // 
            this.chkProductos.AutoSize = true;
            this.chkProductos.Location = new System.Drawing.Point(42, 163);
            this.chkProductos.Name = "chkProductos";
            this.chkProductos.Size = new System.Drawing.Size(128, 17);
            this.chkProductos.TabIndex = 15;
            this.chkProductos.Text = "Gestion de Productos";
            this.chkProductos.UseVisualStyleBackColor = true;
            this.chkProductos.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // chkClientes
            // 
            this.chkClientes.AutoSize = true;
            this.chkClientes.Location = new System.Drawing.Point(42, 115);
            this.chkClientes.Name = "chkClientes";
            this.chkClientes.Size = new System.Drawing.Size(117, 17);
            this.chkClientes.TabIndex = 16;
            this.chkClientes.Text = "Gestion de Clientes";
            this.chkClientes.UseVisualStyleBackColor = true;
            this.chkClientes.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // chkPromociones
            // 
            this.chkPromociones.AutoSize = true;
            this.chkPromociones.Location = new System.Drawing.Point(42, 92);
            this.chkPromociones.Name = "chkPromociones";
            this.chkPromociones.Size = new System.Drawing.Size(87, 17);
            this.chkPromociones.TabIndex = 17;
            this.chkPromociones.Text = "Promociones";
            this.chkPromociones.UseVisualStyleBackColor = true;
            this.chkPromociones.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // chkCotizaciones
            // 
            this.chkCotizaciones.AutoSize = true;
            this.chkCotizaciones.Location = new System.Drawing.Point(42, 69);
            this.chkCotizaciones.Name = "chkCotizaciones";
            this.chkCotizaciones.Size = new System.Drawing.Size(86, 17);
            this.chkCotizaciones.TabIndex = 19;
            this.chkCotizaciones.Text = "Cotizaciones";
            this.chkCotizaciones.UseVisualStyleBackColor = true;
            this.chkCotizaciones.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // chkStock
            // 
            this.chkStock.AutoSize = true;
            this.chkStock.Location = new System.Drawing.Point(42, 19);
            this.chkStock.Name = "chkStock";
            this.chkStock.Size = new System.Drawing.Size(54, 17);
            this.chkStock.TabIndex = 18;
            this.chkStock.Text = "Stock";
            this.chkStock.UseVisualStyleBackColor = true;
            this.chkStock.CheckedChanged += new System.EventHandler(this.chkPermisos_CheckedChanged);
            // 
            // grBRoles
            // 
            this.grBRoles.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grBRoles.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.grBRoles.Controls.Add(this.lblRoles);
            this.grBRoles.Controls.Add(this.rdbAdministrador);
            this.grBRoles.Controls.Add(this.rdbVendedor);
            this.grBRoles.Controls.Add(this.rdbDistribuidor);
            this.grBRoles.Controls.Add(this.rdbAlmacen);
            this.grBRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grBRoles.Location = new System.Drawing.Point(36, 177);
            this.grBRoles.Name = "grBRoles";
            this.grBRoles.Size = new System.Drawing.Size(200, 98);
            this.grBRoles.TabIndex = 27;
            this.grBRoles.TabStop = false;
            this.grBRoles.Enter += new System.EventHandler(this.grBRoles_Enter);
            // 
            // lblRoles
            // 
            this.lblRoles.AutoSize = true;
            this.lblRoles.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoles.Location = new System.Drawing.Point(4, 48);
            this.lblRoles.Name = "lblRoles";
            this.lblRoles.Size = new System.Drawing.Size(52, 16);
            this.lblRoles.TabIndex = 20;
            this.lblRoles.Text = "Roles:";
            // 
            // rdbAdministrador
            // 
            this.rdbAdministrador.AutoSize = true;
            this.rdbAdministrador.Location = new System.Drawing.Point(80, 14);
            this.rdbAdministrador.Name = "rdbAdministrador";
            this.rdbAdministrador.Size = new System.Drawing.Size(88, 17);
            this.rdbAdministrador.TabIndex = 21;
            this.rdbAdministrador.TabStop = true;
            this.rdbAdministrador.Text = "Administrador";
            this.rdbAdministrador.UseVisualStyleBackColor = true;
            this.rdbAdministrador.CheckedChanged += new System.EventHandler(this.rdbRoles_CheckedChanged);
            // 
            // rdbVendedor
            // 
            this.rdbVendedor.AutoSize = true;
            this.rdbVendedor.Location = new System.Drawing.Point(80, 36);
            this.rdbVendedor.Name = "rdbVendedor";
            this.rdbVendedor.Size = new System.Drawing.Size(71, 17);
            this.rdbVendedor.TabIndex = 22;
            this.rdbVendedor.TabStop = true;
            this.rdbVendedor.Text = "Vendedor";
            this.rdbVendedor.UseVisualStyleBackColor = true;
            this.rdbVendedor.CheckedChanged += new System.EventHandler(this.rdbRoles_CheckedChanged);
            // 
            // rdbDistribuidor
            // 
            this.rdbDistribuidor.AutoSize = true;
            this.rdbDistribuidor.Location = new System.Drawing.Point(80, 59);
            this.rdbDistribuidor.Name = "rdbDistribuidor";
            this.rdbDistribuidor.Size = new System.Drawing.Size(77, 17);
            this.rdbDistribuidor.TabIndex = 24;
            this.rdbDistribuidor.TabStop = true;
            this.rdbDistribuidor.Text = "Distribuidor";
            this.rdbDistribuidor.UseVisualStyleBackColor = true;
            this.rdbDistribuidor.CheckedChanged += new System.EventHandler(this.rdbRoles_CheckedChanged);
            // 
            // rdbAlmacen
            // 
            this.rdbAlmacen.AutoSize = true;
            this.rdbAlmacen.Location = new System.Drawing.Point(80, 78);
            this.rdbAlmacen.Name = "rdbAlmacen";
            this.rdbAlmacen.Size = new System.Drawing.Size(66, 17);
            this.rdbAlmacen.TabIndex = 23;
            this.rdbAlmacen.TabStop = true;
            this.rdbAlmacen.Text = "Almacen";
            this.rdbAlmacen.UseVisualStyleBackColor = true;
            this.rdbAlmacen.CheckedChanged += new System.EventHandler(this.rdbRoles_CheckedChanged);
            // 
            // lblNombreU
            // 
            this.lblNombreU.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombreU.AutoSize = true;
            this.lblNombreU.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreU.Location = new System.Drawing.Point(47, 39);
            this.lblNombreU.Name = "lblNombreU";
            this.lblNombreU.Size = new System.Drawing.Size(68, 16);
            this.lblNombreU.TabIndex = 26;
            this.lblNombreU.Text = "Nombre:";
            // 
            // txtNombreU
            // 
            this.txtNombreU.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreU.Location = new System.Drawing.Point(50, 58);
            this.txtNombreU.Name = "txtNombreU";
            this.txtNombreU.Size = new System.Drawing.Size(110, 20);
            this.txtNombreU.TabIndex = 25;
            this.txtNombreU.TextChanged += new System.EventHandler(this.txtNombreU_TextChanged);
            this.txtNombreU.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombreU_KeyPress);
            // 
            // lblContraseña
            // 
            this.lblContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseña.Location = new System.Drawing.Point(47, 132);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(97, 16);
            this.lblContraseña.TabIndex = 4;
            this.lblContraseña.Text = "Contraseña:";
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(47, 85);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 16);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email:";
            // 
            // lblInfoUsuario
            // 
            this.lblInfoUsuario.AutoSize = true;
            this.lblInfoUsuario.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoUsuario.Location = new System.Drawing.Point(6, 9);
            this.lblInfoUsuario.Name = "lblInfoUsuario";
            this.lblInfoUsuario.Size = new System.Drawing.Size(193, 21);
            this.lblInfoUsuario.TabIndex = 2;
            this.lblInfoUsuario.Text = "Informacion del usuario";
            // 
            // txtContraseña
            // 
            this.txtContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContraseña.Location = new System.Drawing.Point(50, 151);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(110, 20);
            this.txtContraseña.TabIndex = 2;
            this.txtContraseña.UseSystemPasswordChar = true;
            this.txtContraseña.TextChanged += new System.EventHandler(this.txtContraseña_TextChanged);
            this.txtContraseña.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContraseña_KeyPress);
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Location = new System.Drawing.Point(50, 104);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(110, 20);
            this.txtEmail.TabIndex = 1;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // lblTotalUsuarios
            // 
            this.lblTotalUsuarios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalUsuarios.AutoSize = true;
            this.lblTotalUsuarios.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUsuarios.Location = new System.Drawing.Point(538, 150);
            this.lblTotalUsuarios.Name = "lblTotalUsuarios";
            this.lblTotalUsuarios.Size = new System.Drawing.Size(118, 17);
            this.lblTotalUsuarios.TabIndex = 23;
            this.lblTotalUsuarios.Text = "Total de usuarios:";
            // 
            // btnModificar
            // 
            this.btnModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificar.BackColor = System.Drawing.Color.Goldenrod;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Yellow;
            this.btnModificar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Image = global::Formulario1.Properties.Resources.edit;
            this.btnModificar.Location = new System.Drawing.Point(712, 212);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 33);
            this.btnModificar.TabIndex = 24;
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBorrar.BackColor = System.Drawing.Color.Red;
            this.btnBorrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnBorrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnBorrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrar.Image = global::Formulario1.Properties.Resources.delete;
            this.btnBorrar.Location = new System.Drawing.Point(712, 251);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 36);
            this.btnBorrar.TabIndex = 19;
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Image = global::Formulario1.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(712, 293);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 37);
            this.btnCancelar.TabIndex = 18;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Image = global::Formulario1.Properties.Resources.add;
            this.btnAgregar.Location = new System.Drawing.Point(712, 173);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 33);
            this.btnAgregar.TabIndex = 17;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormVentanaUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(812, 670);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.lblTotalUsuarios);
            this.Controls.Add(this.grBInfo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grBBuscar);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gBTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormVentanaUsuarios";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gBTop.ResumeLayout(false);
            this.grBFechaUbicacion.ResumeLayout(false);
            this.grBFechaUbicacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grBBuscar.ResumeLayout(false);
            this.grBBuscar.PerformLayout();
            this.grBInfo.ResumeLayout(false);
            this.grBInfo.PerformLayout();
            this.grBPermisos.ResumeLayout(false);
            this.grBPermisos.PerformLayout();
            this.grBRoles.ResumeLayout(false);
            this.grBRoles.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gBTop;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnPromo;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnCotizaciones;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.GroupBox grBBuscar;
        private System.Windows.Forms.TextBox txtBuscarUsuario;
        private System.Windows.Forms.Label txtBuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pBLogo;
        private System.Windows.Forms.GroupBox grBInfo;
        private System.Windows.Forms.CheckBox chkCotizaciones;
        private System.Windows.Forms.CheckBox chkStock;
        private System.Windows.Forms.CheckBox chkPromociones;
        private System.Windows.Forms.CheckBox chkClientes;
        private System.Windows.Forms.CheckBox chkProductos;
        private System.Windows.Forms.CheckBox chkVentas;
        private System.Windows.Forms.Label lblPermisos;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblInfoUsuario;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblRoles;
        private System.Windows.Forms.RadioButton rdbDistribuidor;
        private System.Windows.Forms.RadioButton rdbAlmacen;
        private System.Windows.Forms.RadioButton rdbVendedor;
        private System.Windows.Forms.RadioButton rdbAdministrador;
        private System.Windows.Forms.Label lblNombreU;
        private System.Windows.Forms.TextBox txtNombreU;
        private System.Windows.Forms.GroupBox grBRoles;
        private System.Windows.Forms.GroupBox grBPermisos;
        private System.Windows.Forms.CheckBox chkUsuarios;
        private System.Windows.Forms.Label lblTotalUsuarios;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.GroupBox grBFechaUbicacion;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Timer timer1;
    }
}