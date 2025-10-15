namespace citasmedicas.PRESENTACION
{
    partial class frmPaciente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPaciente));
            this.tabGeneral = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnnuevoregistro = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnbuscar = new System.Windows.Forms.Button();
            this.txtbuscar = new System.Windows.Forms.TextBox();
            this.dglistado = new System.Windows.Forms.DataGridView();
            this.Seleccionar = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.grupopaciente = new System.Windows.Forms.GroupBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtapellido = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtdireccion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtfecha = new System.Windows.Forms.DateTimePicker();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtedad = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPA = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txttemp = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtpeso = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnguardar = new System.Windows.Forms.Button();
            this.btnactualizar = new System.Windows.Forms.Button();
            this.btncancelar = new System.Windows.Forms.Button();
            this.btnexamenes = new System.Windows.Forms.Button();
            this.grupoexamen = new System.Windows.Forms.GroupBox();
            this.lbltotal = new System.Windows.Forms.Label();
            this.btneliminar = new System.Windows.Forms.Button();
            this.chkseleccionar = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.txtidex = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.dgexamenes = new System.Windows.Forms.DataGridView();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabGeneral.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dglistado)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.grupopaciente.SuspendLayout();
            this.panel1.SuspendLayout();
            this.grupoexamen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgexamenes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabGeneral
            // 
            this.tabGeneral.Controls.Add(this.tabPage1);
            this.tabGeneral.Controls.Add(this.tabPage2);
            this.tabGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabGeneral.Location = new System.Drawing.Point(0, 1);
            this.tabGeneral.Name = "tabGeneral";
            this.tabGeneral.SelectedIndex = 0;
            this.tabGeneral.Size = new System.Drawing.Size(997, 647);
            this.tabGeneral.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.tabPage1.Controls.Add(this.lbltotal);
            this.tabPage1.Controls.Add(this.btnnuevoregistro);
            this.tabPage1.Controls.Add(this.btneliminar);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.chkseleccionar);
            this.tabPage1.Controls.Add(this.btnbuscar);
            this.tabPage1.Controls.Add(this.txtbuscar);
            this.tabPage1.Controls.Add(this.dglistado);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(989, 621);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "LISTADO DE PACIENTES";
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // btnnuevoregistro
            // 
            this.btnnuevoregistro.Image = ((System.Drawing.Image)(resources.GetObject("btnnuevoregistro.Image")));
            this.btnnuevoregistro.Location = new System.Drawing.Point(700, 13);
            this.btnnuevoregistro.Name = "btnnuevoregistro";
            this.btnnuevoregistro.Size = new System.Drawing.Size(102, 40);
            this.btnnuevoregistro.TabIndex = 4;
            this.btnnuevoregistro.Text = "NUEVO";
            this.btnnuevoregistro.UseVisualStyleBackColor = true;
            this.btnnuevoregistro.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(558, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "NUEVO REGISTRO";
            // 
            // btnbuscar
            // 
            this.btnbuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnbuscar.Image")));
            this.btnbuscar.Location = new System.Drawing.Point(422, 10);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(102, 40);
            this.btnbuscar.TabIndex = 2;
            this.btnbuscar.Text = "buscar";
            this.btnbuscar.UseVisualStyleBackColor = true;
            this.btnbuscar.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtbuscar
            // 
            this.txtbuscar.Location = new System.Drawing.Point(8, 21);
            this.txtbuscar.Name = "txtbuscar";
            this.txtbuscar.Size = new System.Drawing.Size(408, 20);
            this.txtbuscar.TabIndex = 1;
            // 
            // dglistado
            // 
            this.dglistado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dglistado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Seleccionar});
            this.dglistado.Location = new System.Drawing.Point(8, 77);
            this.dglistado.Name = "dglistado";
            this.dglistado.Size = new System.Drawing.Size(981, 464);
            this.dglistado.TabIndex = 0;
            this.dglistado.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Seleccionar
            // 
            this.Seleccionar.HeaderText = "Seleccionar";
            this.Seleccionar.Name = "Seleccionar";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.grupoexamen);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.grupopaciente);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(989, 621);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ACTUALIZACION DE DATOS";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // grupopaciente
            // 
            this.grupopaciente.Controls.Add(this.txtpeso);
            this.grupopaciente.Controls.Add(this.label9);
            this.grupopaciente.Controls.Add(this.txttemp);
            this.grupopaciente.Controls.Add(this.label8);
            this.grupopaciente.Controls.Add(this.txtPA);
            this.grupopaciente.Controls.Add(this.label7);
            this.grupopaciente.Controls.Add(this.txtedad);
            this.grupopaciente.Controls.Add(this.label6);
            this.grupopaciente.Controls.Add(this.txtid);
            this.grupopaciente.Controls.Add(this.dtfecha);
            this.grupopaciente.Controls.Add(this.label5);
            this.grupopaciente.Controls.Add(this.txtdireccion);
            this.grupopaciente.Controls.Add(this.label4);
            this.grupopaciente.Controls.Add(this.txtapellido);
            this.grupopaciente.Controls.Add(this.label3);
            this.grupopaciente.Controls.Add(this.label2);
            this.grupopaciente.Controls.Add(this.txtnombre);
            this.grupopaciente.Location = new System.Drawing.Point(1, 4);
            this.grupopaciente.Name = "grupopaciente";
            this.grupopaciente.Size = new System.Drawing.Size(981, 184);
            this.grupopaciente.TabIndex = 0;
            this.grupopaciente.TabStop = false;
            this.grupopaciente.Text = "DATOS PACIENTE:";
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(109, 66);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(115, 20);
            this.txtnombre.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "NOMBRE";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "APELLIDOS";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtapellido
            // 
            this.txtapellido.Location = new System.Drawing.Point(109, 106);
            this.txtapellido.Name = "txtapellido";
            this.txtapellido.Size = new System.Drawing.Size(154, 20);
            this.txtapellido.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "DIRECCION";
            // 
            // txtdireccion
            // 
            this.txtdireccion.Location = new System.Drawing.Point(109, 149);
            this.txtdireccion.Name = "txtdireccion";
            this.txtdireccion.Size = new System.Drawing.Size(154, 20);
            this.txtdireccion.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "FECHA";
            // 
            // dtfecha
            // 
            this.dtfecha.Location = new System.Drawing.Point(110, 24);
            this.dtfecha.Name = "dtfecha";
            this.dtfecha.Size = new System.Drawing.Size(164, 20);
            this.dtfecha.TabIndex = 7;
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(290, 24);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(115, 20);
            this.txtid.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(440, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "EDAD";
            // 
            // txtedad
            // 
            this.txtedad.Location = new System.Drawing.Point(498, 24);
            this.txtedad.Name = "txtedad";
            this.txtedad.Size = new System.Drawing.Size(115, 20);
            this.txtedad.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(440, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(23, 13);
            this.label7.TabIndex = 11;
            this.label7.Text = "PA";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // txtPA
            // 
            this.txtPA.Location = new System.Drawing.Point(498, 62);
            this.txtPA.Name = "txtPA";
            this.txtPA.Size = new System.Drawing.Size(115, 20);
            this.txtPA.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(440, 106);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "TEMP";
            // 
            // txttemp
            // 
            this.txttemp.Location = new System.Drawing.Point(498, 101);
            this.txttemp.Name = "txttemp";
            this.txttemp.Size = new System.Drawing.Size(115, 20);
            this.txttemp.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(440, 152);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 13);
            this.label9.TabIndex = 15;
            this.label9.Text = "PESO";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txtpeso
            // 
            this.txtpeso.Location = new System.Drawing.Point(498, 149);
            this.txtpeso.Name = "txtpeso";
            this.txtpeso.Size = new System.Drawing.Size(115, 20);
            this.txtpeso.TabIndex = 16;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnguardar);
            this.panel1.Controls.Add(this.btnactualizar);
            this.panel1.Controls.Add(this.btncancelar);
            this.panel1.Controls.Add(this.btnexamenes);
            this.panel1.Location = new System.Drawing.Point(3, 194);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(432, 72);
            this.panel1.TabIndex = 1;
            // 
            // btnguardar
            // 
            this.btnguardar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnguardar.BackgroundImage")));
            this.btnguardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnguardar.Location = new System.Drawing.Point(3, 3);
            this.btnguardar.Name = "btnguardar";
            this.btnguardar.Size = new System.Drawing.Size(100, 55);
            this.btnguardar.TabIndex = 0;
            this.btnguardar.Text = "GUARDAR";
            this.btnguardar.UseVisualStyleBackColor = true;
            this.btnguardar.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnactualizar
            // 
            this.btnactualizar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnactualizar.BackgroundImage")));
            this.btnactualizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnactualizar.Location = new System.Drawing.Point(109, 3);
            this.btnactualizar.Name = "btnactualizar";
            this.btnactualizar.Size = new System.Drawing.Size(100, 55);
            this.btnactualizar.TabIndex = 1;
            this.btnactualizar.Text = "ACTUALIZAR";
            this.btnactualizar.UseVisualStyleBackColor = true;
            // 
            // btncancelar
            // 
            this.btncancelar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btncancelar.BackgroundImage")));
            this.btncancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btncancelar.Location = new System.Drawing.Point(215, 3);
            this.btncancelar.Name = "btncancelar";
            this.btncancelar.Size = new System.Drawing.Size(100, 55);
            this.btncancelar.TabIndex = 2;
            this.btncancelar.Text = "CANCELAR";
            this.btncancelar.UseVisualStyleBackColor = true;
            this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);
            // 
            // btnexamenes
            // 
            this.btnexamenes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnexamenes.BackgroundImage")));
            this.btnexamenes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnexamenes.Location = new System.Drawing.Point(321, 3);
            this.btnexamenes.Name = "btnexamenes";
            this.btnexamenes.Size = new System.Drawing.Size(105, 55);
            this.btnexamenes.TabIndex = 3;
            this.btnexamenes.Text = "EXAMENES";
            this.btnexamenes.UseVisualStyleBackColor = true;
            this.btnexamenes.Click += new System.EventHandler(this.btnexamenes_Click);
            // 
            // grupoexamen
            // 
            this.grupoexamen.Controls.Add(this.button3);
            this.grupoexamen.Controls.Add(this.dgexamenes);
            this.grupoexamen.Controls.Add(this.textBox5);
            this.grupoexamen.Controls.Add(this.label14);
            this.grupoexamen.Controls.Add(this.button4);
            this.grupoexamen.Controls.Add(this.textBox3);
            this.grupoexamen.Controls.Add(this.label13);
            this.grupoexamen.Controls.Add(this.textBox2);
            this.grupoexamen.Controls.Add(this.label12);
            this.grupoexamen.Controls.Add(this.textBox1);
            this.grupoexamen.Controls.Add(this.label11);
            this.grupoexamen.Controls.Add(this.txtidex);
            this.grupoexamen.Controls.Add(this.dateTimePicker2);
            this.grupoexamen.Controls.Add(this.label10);
            this.grupoexamen.Location = new System.Drawing.Point(1, 273);
            this.grupoexamen.Name = "grupoexamen";
            this.grupoexamen.Size = new System.Drawing.Size(981, 342);
            this.grupoexamen.TabIndex = 2;
            this.grupoexamen.TabStop = false;
            this.grupoexamen.Text = "CONTROL CLINICO DE EXAMENES";
            this.grupoexamen.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.BackColor = System.Drawing.Color.DarkGray;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.Location = new System.Drawing.Point(661, 497);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(174, 20);
            this.lbltotal.TabIndex = 7;
            this.lbltotal.Text = "TOTAL REGISTROS";
            // 
            // btneliminar
            // 
            this.btneliminar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btneliminar.BackgroundImage")));
            this.btneliminar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btneliminar.Location = new System.Drawing.Point(181, 481);
            this.btneliminar.Name = "btneliminar";
            this.btneliminar.Size = new System.Drawing.Size(57, 54);
            this.btneliminar.TabIndex = 6;
            this.btneliminar.Text = "borrar";
            this.btneliminar.UseVisualStyleBackColor = true;
            // 
            // chkseleccionar
            // 
            this.chkseleccionar.AutoSize = true;
            this.chkseleccionar.BackColor = System.Drawing.Color.LightGray;
            this.chkseleccionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkseleccionar.Location = new System.Drawing.Point(21, 493);
            this.chkseleccionar.Name = "chkseleccionar";
            this.chkseleccionar.Size = new System.Drawing.Size(154, 24);
            this.chkseleccionar.TabIndex = 5;
            this.chkseleccionar.Text = "SELECCIONAR";
            this.chkseleccionar.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(28, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(47, 13);
            this.label10.TabIndex = 7;
            this.label10.Text = "FECHA";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(96, 29);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(164, 20);
            this.dateTimePicker2.TabIndex = 8;
            // 
            // txtidex
            // 
            this.txtidex.Location = new System.Drawing.Point(290, 29);
            this.txtidex.Name = "txtidex";
            this.txtidex.Size = new System.Drawing.Size(115, 20);
            this.txtidex.TabIndex = 17;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(28, 72);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(119, 13);
            this.label11.TabIndex = 18;
            this.label11.Text = "DATOS POSITIVOS";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(31, 98);
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(374, 20);
            this.textBox1.TabIndex = 19;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(28, 133);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(201, 13);
            this.label12.TabIndex = 20;
            this.label12.Text = "EXAMENES COMPLEMENTARIOS";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(31, 162);
            this.textBox2.Name = "textBox2";
            this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox2.Size = new System.Drawing.Size(374, 20);
            this.textBox2.TabIndex = 21;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(28, 199);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(128, 13);
            this.label13.TabIndex = 22;
            this.label13.Text = "IMPRESION CLINICA";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(31, 226);
            this.textBox3.Name = "textBox3";
            this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox3.Size = new System.Drawing.Size(374, 20);
            this.textBox3.TabIndex = 23;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(28, 262);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(96, 13);
            this.label14.TabIndex = 24;
            this.label14.Text = "TRATAMIENTO";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(31, 301);
            this.textBox5.Name = "textBox5";
            this.textBox5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox5.Size = new System.Drawing.Size(374, 20);
            this.textBox5.TabIndex = 25;
            // 
            // dgexamenes
            // 
            this.dgexamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgexamenes.Location = new System.Drawing.Point(432, 10);
            this.dgexamenes.Name = "dgexamenes";
            this.dgexamenes.Size = new System.Drawing.Size(468, 326);
            this.dgexamenes.TabIndex = 26;
            // 
            // button3
            // 
            this.button3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button3.BackgroundImage")));
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button3.Location = new System.Drawing.Point(906, 10);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(69, 55);
            this.button3.TabIndex = 27;
            this.button3.Text = "GUARDAR";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button4.BackgroundImage")));
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button4.Location = new System.Drawing.Point(906, 71);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(69, 55);
            this.button4.TabIndex = 4;
            this.button4.Text = "ACTUALIZAR";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(998, 649);
            this.Controls.Add(this.tabGeneral);
            this.Name = "frmPaciente";
            this.Text = "Datos Del Paciente";
            this.Load += new System.EventHandler(this.frmPaciente_Load);
            this.tabGeneral.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dglistado)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.grupopaciente.ResumeLayout(false);
            this.grupopaciente.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.grupoexamen.ResumeLayout(false);
            this.grupoexamen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgexamenes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabGeneral;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dglistado;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Seleccionar;
        private System.Windows.Forms.Button btnbuscar;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.Button btnnuevoregistro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grupopaciente;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtedad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.DateTimePicker dtfecha;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtdireccion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtapellido;
        private System.Windows.Forms.TextBox txtPA;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txttemp;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtpeso;
        private System.Windows.Forms.FlowLayoutPanel panel1;
        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.Button btnactualizar;
        private System.Windows.Forms.Button btncancelar;
        private System.Windows.Forms.Button btnexamenes;
        private System.Windows.Forms.GroupBox grupoexamen;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Button btneliminar;
        private System.Windows.Forms.CheckBox chkseleccionar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtidex;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dgexamenes;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}