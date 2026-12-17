using System;
using System.Windows.Forms;

namespace Reservas_del_hotel
{
    public partial class Form1 : Form
    {
        // contador de reservas y acumulador de ingresos
        int contador = 0;
        decimal acumulador = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // metodo para validar los campos con el ErrorProvider
        private bool Validar()
        {
            bool ok = true;
            errorProvider1.Clear();

            // huesped: no puede estar vacio ni tener numeros o simbolos
            string nombre = txtHuesped.Text.Trim();
            if (nombre == "")
            {
                errorProvider1.SetError(txtHuesped, "Escriba el nombre del huésped");
                ok = false;
            }
            else
            {
                foreach (char c in nombre)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        errorProvider1.SetError(txtHuesped, "El nombre solo puede tener letras");
                        ok = false;
                        break;
                    }
                }
            }

            // telefono: 10 digitos, se permiten guiones
            string tel = txtTelefono.Text.Replace("-", "").Trim();
            bool telOk = tel.Length == 10;
            foreach (char c in tel)
            {
                if (!char.IsDigit(c))
                {
                    telOk = false;
                }
            }
            if (!telOk)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos");
                ok = false;
            }

            // habitacion: entre 101 y 120
            int hab;
            if (!int.TryParse(txtHabitacion.Text, out hab) || hab < 101 || hab > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120");
                ok = false;
            }

            // tipo: tiene que haber algo seleccionado
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione el tipo de habitación");
                ok = false;
            }

            // noches: entero entre 1 y 30
            int noches;
            if (!int.TryParse(txtNoches.Text, out noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un número entero entre 1 y 30");
                ok = false;
            }

            return ok;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // primero valido, si hay errores muestro el mensaje y me salgo
            if (!Validar())
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int habitacion = int.Parse(txtHabitacion.Text);
            int noches = int.Parse(txtNoches.Text);

            // si son mas de 15 noches pide confirmacion de gerencia
            if (noches > 15)
            {
                DialogResult respuesta = MessageBox.Show(
                    "La estadía es de más de 15 noches y requiere confirmación de gerencia. ¿Desea continuar?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No)
                {
                    return;
                }
            }

            // tarifa segun el tipo de habitacion
            decimal tarifa = 0;
            if (cboTipo.Text == "Sencilla")
            {
                tarifa = 2000;
            }
            else if (cboTipo.Text == "Doble")
            {
                tarifa = 3200;
            }
            else if (cboTipo.Text == "Suite")
            {
                tarifa = 5500;
            }

            // calculos
            decimal importe = tarifa * noches;

            // descuento del 10% desde 5 noches
            if (noches >= 5)
            {
                importe = importe - (importe * 0.10m);
            }

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            // muestro los resultados
            lblResultado.Text = "Importe: RD$ " + importe.ToString("N2") +
                                "   ITBIS: RD$ " + itbis.ToString("N2") +
                                "   Total: RD$ " + total.ToString("N2");

            // actualizo el contador y el acumulador
            contador++;
            acumulador = acumulador + total;
            lblAcumulado.Text = "Reservas: " + contador +
                                "   Ingresos: RD$ " + acumulador.ToString("N2");

            // desactivo el boton para que no registre dos veces
            btnRegistrar.Enabled = false;

            MessageBox.Show("Reserva registrada.\nHabitación: " + habitacion +
                            "\nTotal: RD$ " + total.ToString("N2"),
                            "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            // limpio los campos pero NO el contador ni el acumulador
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;
            errorProvider1.Clear();
            lblResultado.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";

            // activo otra vez el boton registrar
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea confirmar la reserva y salir?",
                "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void lblHabitacion_Click(object sender, EventArgs e)
        {

        }
    }
}