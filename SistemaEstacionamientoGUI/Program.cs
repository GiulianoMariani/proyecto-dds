using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions; // <-- NECESARIO PARA LAS VALIDACIONES

namespace SistemaEstacionamientoGUI
{
    public class MainForm : Form
    {
        // Controles
        private TextBox txtPatente;
        private ComboBox cmbTipoVehiculo;
        private Button btnIngresar;
        private Button btnRetirar;
        private Button btnReporte;
        private DataGridView gridVehiculos;
        private Label lblMensaje;
        private Panel pnlHeader;

        private GestorBaseDatos db = new GestorBaseDatos();

        // Colores
        Color ColorPrimario = Color.FromArgb(44, 62, 80);
        Color ColorExito = Color.FromArgb(39, 174, 96);
        Color ColorPeligro = Color.FromArgb(192, 57, 43);
        Color ColorInfo = Color.FromArgb(52, 152, 219);
        Color ColorFondo = Color.FromArgb(236, 240, 241);

        public MainForm()
        {
            this.Text = "Parking Control Pro";
            this.Size = new Size(800, 500);
            this.BackColor = ColorFondo;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            //icono para el progrma
            this.Icon = new Icon("IconoSistemaEstacionamiento.ico");

            // --- PANEL PrimaRIO ---
            pnlHeader = new Panel() { Dock = DockStyle.Top, Height = 60, BackColor = ColorPrimario };
            Label lblTitulo = new Label() { 
                Text = "SISTEMA DE GESTIÓN DE ESTACIONAMIENTO", 
                ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), 
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill 
            };
            pnlHeader.Controls.Add(lblTitulo);

            // --- CONTROLES DE ENTRADA ---
            Label lblPatente = new Label() { Text = "PATENTE:", Location = new Point(30, 85), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtPatente = new TextBox() { Location = new Point(30, 105), Width = 120, Font = new Font("Segoe UI", 12F), CharacterCasing = CharacterCasing.Upper };

            Label lblTipo = new Label() { Text = "TIPO DE VEHÍCULO:", Location = new Point(170, 85), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbTipoVehiculo = new ComboBox() { Location = new Point(170, 105), Width = 130, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipoVehiculo.Items.AddRange(new string[] { "Auto", "Moto", "Camioneta", "Camión" });
            cmbTipoVehiculo.SelectedIndex = 0;

            // --- BOTONES ---
            btnIngresar = CrearBoton("INGRESAR", 320, 103, ColorExito);
            btnIngresar.Click += BtnIngresar_Click;

            btnRetirar = CrearBoton("RETIRAR", 440, 103, ColorPeligro);
            btnRetirar.Click += BtnRetirar_Click;

            btnReporte = CrearBoton("CAJA DIARIA", 560, 103, ColorInfo);
            btnReporte.Width = 100;
            btnReporte.Click += BtnReporte_Click;

            Button btnHistorial = CrearBoton("HISTORIAL", 670, 103, Color.FromArgb(142, 68, 173)); // Botón morado
            btnHistorial.Width = 100;
            btnHistorial.Click += (s, e) => {
                ReporteHistoricoForm ventanaHistorico = new ReporteHistoricoForm(db);
                ventanaHistorico.ShowDialog();
            };

            // --- TABLA ---
            gridVehiculos = new DataGridView() { 
                Location = new Point(30, 160), Size = new Size(720, 240), BackgroundColor = Color.White, 
                BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, 
                RowHeadersVisible = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, 
                EnableHeadersVisualStyles = false 
            };
            gridVehiculos.ColumnHeadersHeight = 40;
            gridVehiculos.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimario;
            gridVehiculos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridVehiculos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridVehiculos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridVehiculos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(189, 195, 199);
            gridVehiculos.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridVehiculos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 243, 244);
            gridVehiculos.CellClick += GridVehiculos_CellClick;
//nuevo 12/12
            lblMensaje = new Label() { Location = new Point(30, 420), Size = new Size(575, 30), Text = "Listo para operar.", TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F, FontStyle.Italic), ForeColor = ColorPrimario };

            Button btnTarifas = CrearBoton("⚙ TARIFAS", 615, 417, Color.FromArgb(127, 140, 141));
            btnTarifas.Size = new Size(135, 34);
            btnTarifas.Click += (s, e) => {
                using (LoginAdminForm login = new LoginAdminForm(db))
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        GestionTarifasForm ventanaTarifas = new GestionTarifasForm(db);
                        ventanaTarifas.ShowDialog();
                    }
                }
            };
            this.Controls.Add(pnlHeader);
            this.Controls.Add(lblPatente);
            this.Controls.Add(txtPatente);
            this.Controls.Add(lblTipo);
            this.Controls.Add(cmbTipoVehiculo);
            this.Controls.Add(btnIngresar);
            this.Controls.Add(btnRetirar);
            this.Controls.Add(btnReporte);
            this.Controls.Add(gridVehiculos);
            this.Controls.Add(lblMensaje);
            this.Controls.Add(btnHistorial);
            //nuevo 12/12 
            this.Controls.Add(btnTarifas);

            // Carga inicial
            ActualizarTabla();

            // === TEMPORIZADOR DE ACTUALIZACIÓN AUTOMÁTICA ===
            System.Windows.Forms.Timer timerRefresco = new System.Windows.Forms.Timer();
            timerRefresco.Interval = 5000; // (Refresca cada 5 segundos)
            timerRefresco.Tick += (s, ev) => ActualizarTabla();
            timerRefresco.Start();
        }

      
        // MÉTODOS DE LA INTERFAZ
    

        private Button CrearBoton(string texto, int x, int y, Color colorFondo)
        {
            Button btn = new Button() { Text = texto, Location = new Point(x, y), Size = new Size(110, 35), BackColor = colorFondo, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private string ProcesarPatente(string patenteIngresada)
        {
            // 1. Limpiamos espacios y guiones, y pasamos a mayúsculas
            string limpia = patenteIngresada.Replace(" ", "").Replace("-", "").ToUpper();

            // 2. Validamos longitud mínima (5) y máxima (9)
            if (limpia.Length < 5 || limpia.Length > 9)
                throw new Exception("La patente debe tener entre 5 y 9 caracteres.");

            // 3. Validamos que solo contenga letras y números (sin símbolos)
            if (!Regex.IsMatch(limpia, @"^[A-Z0-9]+$"))
                throw new Exception("La patente solo puede contener letras y números.");

            // 4. Debe tener al menos una letra Y al menos un número
            if (!Regex.IsMatch(limpia, @"[A-Z]") || !Regex.IsMatch(limpia, @"[0-9]"))
                throw new Exception("La patente no es válida. Debe contener letras y números.");
            
            // 5. FORMATEO SUAVE (Modelos Argentinos)
            if (Regex.IsMatch(limpia, @"^[A-Z]{3}[0-9]{3}$")) return limpia.Insert(3, " "); // Auto Viejo: AAA 123
            if (Regex.IsMatch(limpia, @"^[A-Z]{2}[0-9]{3}[A-Z]{2}$")) return limpia.Insert(2, " ").Insert(6, " "); // Auto Nuevo: AB 123 CD
            if (Regex.IsMatch(limpia, @"^[A-Z]{1}[0-9]{3}[A-Z]{3}$")) return limpia.Insert(1, " ").Insert(5, " "); // Moto Nueva: A 123 BCD

            // Si es extranjera o de otro formato válido
            return limpia;
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPatente.Text.Trim())) { lblMensaje.Text = "⚠ Error: Debe ingresar una patente."; return; }

            try
            {
                string patenteProcesada = ProcesarPatente(txtPatente.Text.Trim());
                string tipo = cmbTipoVehiculo.SelectedItem.ToString();

                db.IngresarVehiculo(patenteProcesada, tipo);
                
                lblMensaje.Text = $"✅ {tipo} con patente {patenteProcesada} ingresado correctamente.";
                txtPatente.Clear();
                ActualizarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRetirar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPatente.Text.Trim())) { lblMensaje.Text = "⚠ Error: Seleccione o escriba una patente."; return; }

            try
            {
                string patenteProcesada = ProcesarPatente(txtPatente.Text.Trim());

                string ticket = db.RetirarVehiculo(patenteProcesada);
                MessageBox.Show(ticket, "Ticket de Salida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblMensaje.Text = $"💸 Vehículo {patenteProcesada} retirado y cobrado.";
                txtPatente.Clear();
                ActualizarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnReporte_Click(object sender, EventArgs e)
        {
            ReporteForm ventanaReporte = new ReporteForm(db);
            ventanaReporte.ShowDialog();
        }

        private void GridVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtPatente.Text = gridVehiculos.Rows[e.RowIndex].Cells["Patente"].Value.ToString();
            }
        }

        
        private void ActualizarTabla()
        {
            try
            {
                gridVehiculos.DataSource = db.ObtenerVehiculosEstacionados();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al actualizar: " + ex.Message;
            }
        }
    }
//nuevo 28/05
    public class ReporteForm : Form
    {
        public ReporteForm(GestorBaseDatos db)
        {
            this.Text = "Balance Diario";
            this.Size = new Size(350, 250);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel pnlBorde = new Panel() { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(52, 152, 219) };
            Label lblTitulo = new Label() { Text = "CAJA DEL DÍA", Location = new Point(20, 30), AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80) };
            Label lblTotal = new Label() { Location = new Point(20, 80), Size = new Size(300, 40), Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(39, 174, 96) };
            Label lblCantidad = new Label() { Location = new Point(20, 130), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = Color.Gray };
            Button btnCerrar = new Button() { Text = "ENTENDIDO", Location = new Point(100, 170), Width = 150, Height = 35, BackColor = Color.FromArgb(44, 62, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCerrar.Click += (s, ev) => this.Close();

            try {
                db.ObtenerReporteDiario(out decimal total, out int cantidad);
                lblTotal.Text = $"$ {total:N2}";
                lblCantidad.Text = $"Total de vehículos retirados: {cantidad}";
            } catch { lblTotal.Text = "$ 0.00"; }

            this.Controls.Add(pnlBorde);
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(btnCerrar);
        }
    }
    public class ReporteHistoricoForm : Form
    {

        public ReporteHistoricoForm(GestorBaseDatos db)
        {
            this.Text = "Reporte Histórico";
            this.Size = new Size(380, 350);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Un chico borde superior morado para distinguirlo del reporte diario
            Panel pnlBorde = new Panel() { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(142, 68, 173) }; 
            Label lblTitulo = new Label() { Text = "BALANCE HISTÓRICO", Location = new Point(20, 30), AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80) };

            // Calendario "Desde"
            Label lblDesde = new Label() { Text = "Desde fecha:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            DateTimePicker dtpDesde = new DateTimePicker() { Location = new Point(20, 100), Width = 140, Format = DateTimePickerFormat.Short };

            // Calendario "Hasta"
            Label lblHasta = new Label() { Text = "Hasta fecha:", Location = new Point(200, 80), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            DateTimePicker dtpHasta = new DateTimePicker() { Location = new Point(200, 100), Width = 140, Format = DateTimePickerFormat.Short };

            // Botón de cálculo
            Button btnCalcular = new Button() { Text = "CALCULAR PERÍODO", Location = new Point(20, 150), Width = 320, Height = 35, BackColor = Color.FromArgb(142, 68, 173), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCalcular.FlatAppearance.BorderSize = 0;

            // Etiquetas de resultados
            Label lblTotal = new Label() { Location = new Point(20, 205), Size = new Size(320, 40), Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(39, 174, 96), TextAlign = ContentAlignment.MiddleCenter, Text = "$ 0.00" };
            Label lblCantidad = new Label() { Location = new Point(20, 255), Size = new Size(320, 20), Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleCenter, Text = "Total de vehículos: 0" };

            // Evento del botón
            btnCalcular.Click += (s, ev) =>
            {
                if (dtpDesde.Value > dtpHasta.Value)
                {
                    MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.", "Error de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.ObtenerReporteHistorico(dtpDesde.Value, dtpHasta.Value, out decimal total, out int cantidad);
                lblTotal.Text = $"$ {total:N2}";
                lblCantidad.Text = $"Total de vehículos retirados: {cantidad}";
            };

            this.Controls.Add(pnlBorde);
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblDesde);
            this.Controls.Add(dtpDesde);
            this.Controls.Add(lblHasta);
            this.Controls.Add(dtpHasta);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lblCantidad);
        }
    }
        public class LoginAdminForm : Form
    {
        public LoginAdminForm(GestorBaseDatos db)
        {
            this.Text = "Acceso Administrador";
            this.Size = new Size(340, 220);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Panel pnlBorde = new Panel() { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(44, 62, 80) };
            Label lblTitulo = new Label() { Text = "CLAVE DE ADMINISTRADOR", Location = new Point(20, 25), AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80) };
            Label lblSub = new Label() { Text = "Ingrese la clave para modificar tarifas:", Location = new Point(20, 55), AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray };

            TextBox txtClave = new TextBox() { Location = new Point(20, 82), Width = 280, Font = new Font("Segoe UI", 11F), UseSystemPasswordChar = true };

            Button btnIngresar = new Button() { Text = "INGRESAR", Location = new Point(20, 128), Width = 135, Height = 35, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnIngresar.FlatAppearance.BorderSize = 0;

            Button btnCancelar = new Button() { Text = "CANCELAR", Location = new Point(165, 128), Width = 135, Height = 35, BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnCancelar.FlatAppearance.BorderSize = 0;

            btnIngresar.Click += (s, e) =>
            {
                try
                {
                    if (db.ValidarClaveAdmin(txtClave.Text))
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Clave incorrecta.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtClave.Clear();
                        txtClave.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al validar clave: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancelar.Click += (s, e) => this.Close();

            this.AcceptButton = btnIngresar; // Permite confirmar presionando Enter

            this.Controls.Add(pnlBorde);
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblSub);
            this.Controls.Add(txtClave);
            this.Controls.Add(btnIngresar);
            this.Controls.Add(btnCancelar);
        }
    }
    //nuevo 12/12

    public class GestionTarifasForm : Form
    {
        public GestionTarifasForm(GestorBaseDatos db)
        {
            this.Text = "Configuración de Tarifas";
            this.Size = new Size(360, 310);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Panel pnlBorde = new Panel() { Dock = DockStyle.Top, Height = 10, BackColor = Color.FromArgb(39, 174, 96) };
            Label lblTitulo = new Label() { Text = "MODIFICAR TARIFAS", Location = new Point(20, 25), AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80) };

            Label lblTipo = new Label() { Text = "Categoría de vehículo:", Location = new Point(20, 70), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            ComboBox cmbTipos = new ComboBox() { Location = new Point(20, 92), Width = 300, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipos.Items.AddRange(new string[] { "Moto", "Auto", "Camioneta", "Camión" });

            Label lblActual = new Label() { Text = "Tarifa vigente: $ 0.00", Location = new Point(20, 132), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(52, 152, 219) };

            Label lblNuevo = new Label() { Text = "Nuevo valor por hora ($):", Location = new Point(20, 165), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            NumericUpDown numValor = new NumericUpDown() { Location = new Point(20, 187), Width = 300, Font = new Font("Segoe UI", 11F), DecimalPlaces = 2, Maximum = 1000000, Minimum = 1, Increment = 50 };

            Button btnGuardar = new Button() { Text = "GUARDAR TARIFA", Location = new Point(20, 228), Width = 300, Height = 36, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;

            Action cargarTarifaSeleccionada = () =>
            {
                try
                {
                    string tipo = cmbTipos.SelectedItem.ToString();
                    decimal actual = db.ObtenerTarifa(tipo);
                    lblActual.Text = $"Tarifa vigente: $ {actual:N2}";
                    numValor.Value = actual;
                }
                catch (Exception ex)
                {
                    lblActual.Text = "Error al leer tarifa";
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            cmbTipos.SelectedIndexChanged += (s, e) => cargarTarifaSeleccionada();

            btnGuardar.Click += (s, e) =>
            {
                try
                {
                    string tipo = cmbTipos.SelectedItem.ToString();
                    db.ActualizarTarifa(tipo, numValor.Value);
                    MessageBox.Show($"La tarifa de {tipo} se actualizó a $ {numValor.Value:N2}.", "Tarifa Actualizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarTarifaSeleccionada();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            this.Controls.Add(pnlBorde);
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblTipo);
            this.Controls.Add(cmbTipos);
            this.Controls.Add(lblActual);
            this.Controls.Add(lblNuevo);
            this.Controls.Add(numValor);
            this.Controls.Add(btnGuardar);

            cmbTipos.SelectedIndex = 0; // Dispara la carga inicial
        }
    
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}