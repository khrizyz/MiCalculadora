namespace MiCalculadora
{
    public partial class Form1 : Form
    {
        //////////////////////////////////
        ////// Variables de Clase //////
        //////////////////////////////////
        // Variables para el estado de la calculadora
        private double resultado = 0;           // Almacena el resultado acumulado de las operaciones
        private string operador = string.Empty; // Almacena el operador pendiente de ejecutar
        private bool operacionPendiente = false; // Indica si hay una operación esperando el segundo operando
        private bool mostrandoResultado = false; // Indica si estamos mostrando el resultado de una operación
        private bool calculadoraEncendida = true; // Indica si la calculadora está encendida o apagada

        //////////////////////////////////
        ///////// Constructor ///////////
        //////////////////////////////////
        public Form1()
        {
            InitializeComponent();
        }

        //////////////////////////////////
        /// Eventos de Botones Numéricos //
        //////////////////////////////////
        private void btn0_Click(object sender, EventArgs e)
        {
            IngresaNumero("0");
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            IngresaNumero("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            IngresaNumero("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            IngresaNumero("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            IngresaNumero("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            IngresaNumero("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            IngresaNumero("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            IngresaNumero("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            IngresaNumero("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            IngresaNumero("9");
        }

        ////////////////////////////////////////
        // Eventos de Botones de Operaciones //
        //////////////////////////////////////
        
        // Maneja el clic del botón de suma
        private void btnSuma_Click(object sender, EventArgs e)
        {
            ProcesarOperador("+");
        }

        // Maneja el clic del botón de resta
        private void btnResta_Click(object sender, EventArgs e)
        {
            ProcesarOperador("-");
        }

        // Maneja el clic del botón de multiplicación
        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            ProcesarOperador("*");
        }

        // Maneja el clic del botón de división
        private void btnDividir_Click(object sender, EventArgs e)
        {
            ProcesarOperador("/");
        }

        // Maneja el clic del botón igual (=) para mostrar el resultado final
        private void btnResultado_Click(object sender, EventArgs e)
        {
            // Solo procesar si hay una operación pendiente
            if (operacionPendiente)
            {
                double valorPantalla = double.Parse(lblPantalla.Text);
                
                // Ejecutar la operación pendiente
                resultado = EjecutarOperacion(resultado, valorPantalla, operador);
                
                // Mostrar resultado y limpiar estado
                lblPantalla.Text = resultado.ToString();
                operador = string.Empty;
                operacionPendiente = false;
                mostrandoResultado = true;
            }
        }

        //////////////////////////////////
        // Eventos de Botones Especiales //
        //////////////////////////////////
        // Borra toda la información de la calculadora y resetea el estado
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            // Limpiar pantalla
            lblPantalla.Text = "0";
            
            // Resetear todas las variables de estado
            resultado = 0;
            operador = string.Empty;
            operacionPendiente = false;
            mostrandoResultado = false;
        }

        // Agrega un punto decimal si no existe uno ya en el número actual
        private void btnDot_Click(object sender, EventArgs e)
        {
            // Si estamos mostrando resultado, empezar nuevo número
            if (mostrandoResultado)
            {
                lblPantalla.Text = "0";
                mostrandoResultado = false;
            }
            
            // Solo agregar punto si no existe uno ya
            if (!lblPantalla.Text.Contains("."))
            {
                lblPantalla.Text += ".";
            }
        }

        // Controla el encendido y apagado de la calculadora
        private void btnOnOff_Click(object sender, EventArgs e)
        {
            if (calculadoraEncendida)
            {
                // APAGAR la calculadora
                ApagarCalculadora();
            }
            else
            {
                // ENCENDER la calculadora
                EncenderCalculadora();
            }
        }

        //////////////////////////////////
        /////// Métodos Privados ///////
        ///////////////////////////////
        
        // Procesa un operador (+, -, *, /) de manera correcta
        private void ProcesarOperador(string nuevoOperador)
        {
            // Convertir el valor actual de la pantalla a número
            double valorPantalla = double.Parse(lblPantalla.Text);

            // Si hay una operación pendiente, ejecutarla primero
            if (operacionPendiente && !mostrandoResultado)
            {
                // Ejecutar la operación pendiente
                resultado = EjecutarOperacion(resultado, valorPantalla, operador);
                
                // Mostrar el resultado en pantalla
                lblPantalla.Text = resultado.ToString();
            }
            else
            {
                // Es la primera operación, guardar el valor como resultado inicial
                resultado = valorPantalla;
            }

            // Configurar la nueva operación
            operador = nuevoOperador; // Actualizar el operador pendiente
            operacionPendiente = true; // Ahora hay una operación pendiente
            mostrandoResultado = true; // Ahora estamos mostrando el resultado de la operación anterior
        }

        // Ejecuta una operación matemática entre dos números
        private double EjecutarOperacion(double num1, double num2, string operador)
        {
            if (operador == "+")
            {
                return num1 + num2;
            }
            else if (operador == "-")
            {
                return num1 - num2;
            }
            else if (operador == "*")
            {
                return num1 * num2;
            }
            else if (operador == "/")
            {
                // Validación simple de división por cero
                if (num2 == 0)
                {
                    lblPantalla.Text = "Error";
                    ResetearCalculadora();
                    return 0;
                }
                return num1 / num2;
            }
            else
            {
                // Operador no reconocido, devolver el primer número
                return num1;
            }
        }

        // Resetea la calculadora a su estado inicial
        private void ResetearCalculadora()
        {
            resultado = 0;
            operador = string.Empty;
            operacionPendiente = false;
            mostrandoResultado = false;
        }

        // Apaga completamente la calculadora
        private void ApagarCalculadora()
        {
            // Cambiar estado a apagada
            calculadoraEncendida = false;
            
            // Limpiar y apagar pantalla
            lblPantalla.Text = "";
            lblPantalla.Enabled = false;
            
            // Resetear todas las variables de estado
            ResetearCalculadora();
            
            // Deshabilitar TODOS los botones excepto ON/OFF
            btn0.Enabled = false;
            btn1.Enabled = false;
            btn2.Enabled = false;
            btn3.Enabled = false;
            btn4.Enabled = false;
            btn5.Enabled = false;
            btn6.Enabled = false;
            btn7.Enabled = false;
            btn8.Enabled = false;
            btn9.Enabled = false;
            btnDot.Enabled = false;
            btnSuma.Enabled = false;
            btnResta.Enabled = false;
            btnMultiplicar.Enabled = false;
            btnDividir.Enabled = false;
            btnResultado.Enabled = false;
            btnBorrar.Enabled = false;
            
            // El botón ON/OFF siempre queda habilitado
            btnOnOff.Enabled = true;
        }

        // Enciende la calculadora y la deja lista para usar
        private void EncenderCalculadora()
        {
            // Cambiar estado a encendida
            calculadoraEncendida = true;
            
            // Encender pantalla y mostrar 0
            lblPantalla.Enabled = true;
            lblPantalla.Text = "0";
            
            // Resetear todas las variables de estado
            ResetearCalculadora();
            
            // Habilitar TODOS los botones
            btn0.Enabled = true;
            btn1.Enabled = true;
            btn2.Enabled = true;
            btn3.Enabled = true;
            btn4.Enabled = true;
            btn5.Enabled = true;
            btn6.Enabled = true;
            btn7.Enabled = true;
            btn8.Enabled = true;
            btn9.Enabled = true;
            btnDot.Enabled = true;
            btnSuma.Enabled = true;
            btnResta.Enabled = true;
            btnMultiplicar.Enabled = true;
            btnDividir.Enabled = true;
            btnResultado.Enabled = true;
            btnBorrar.Enabled = true;
            btnOnOff.Enabled = true;
        }

        // Ingresa un dígito en la pantalla de la calculadora
        private void IngresaNumero(string numero)
        {
            // Si estamos mostrando un resultado o error, empezar número nuevo
            if (mostrandoResultado || lblPantalla.Text == "Error")
            {
                lblPantalla.Text = numero;
                mostrandoResultado = false;
            }
            else if (lblPantalla.Text == "0")
            {
                // Reemplazar el cero inicial
                lblPantalla.Text = numero;
            }
            else
            {
                // Agregar el dígito al número actual
                lblPantalla.Text += numero;
            }
        }
    }
}
