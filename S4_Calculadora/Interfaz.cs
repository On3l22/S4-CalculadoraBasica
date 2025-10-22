using System.Globalization;

namespace S4_Calculadora
{
    public partial class Interfaz : Form
    {
        // Estado de la calculadora
        private string currentInput = "";
        private decimal? firstOperand = null;
        private char? currentOperator = null;
        private bool resultShown = false;
        private const int MaxLength = 20;
        private readonly CultureInfo ci = CultureInfo.InvariantCulture;

        public Interfaz()
        {
            InitializeComponent();
            WireEvents();
            UpdateDisplay();
        }

        private void WireEvents()
        {
            // Números
            btn0.Click += Number_Click;
            btn1.Click += Number_Click;
            btn2.Click += Number_Click;
            btn3.Click += Number_Click;
            btn4.Click += Number_Click;
            btn5.Click += Number_Click;
            btn6.Click += Number_Click;
            btn7.Click += Number_Click;
            btn8.Click += Number_Click;
            btn9.Click += Number_Click;

            // Punto
            btn_Punto.Click += Punto_Click;

            // Operadores
            btn_Mas.Click += Operator_Click;
            btn_Menos.Click += Operator_Click;
            btn_Mult.Click += Operator_Click;
            btn_Div.Click += Operator_Click;

            // Acciones
            btn_Limp.Click += Limp_Click;
            btn_Elim.Click += Elim_Click;
            btn_Result.Click += Result_Click;
        }

        private void Number_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            string digit = btn.Text;

            // Si acabamos de mostrar un resultado y no hay operador, empezar nuevo número
            if (resultShown && currentOperator == null)
            {
                currentInput = "";
                firstOperand = null;
                resultShown = false;
            }

            if (currentInput.Length >= MaxLength) return;

            // Evitar múltiples ceros a la izquierda
            if (currentInput == "0")
            {
                if (digit == "0") return;
                currentInput = digit;
            }
            else
            {
                currentInput += digit;
            }

            UpdateDisplay();
        }

        private void Punto_Click(object? sender, EventArgs e)
        {
            if (resultShown && currentOperator == null)
            {
                currentInput = "";
                firstOperand = null;
                resultShown = false;
            }

            if (currentInput.Contains(".")) return;

            if (currentInput == "")
                currentInput = "0.";
            else
                currentInput += ".";

            UpdateDisplay();
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            char op = btn.Text[0];

            // Si no hay nada para operar, pero sí hay resultado mostrado, usar ese resultado como primer operando
            if (string.IsNullOrEmpty(currentInput) && firstOperand == null && resultShown)
            {
                if (decimal.TryParse(txBox_Result.Text, NumberStyles.Number, ci, out var r))
                    firstOperand = r;
            }

            // Si no hay primer operando pero sí entrada, fijarla
            if (firstOperand == null)
            {
                if (string.IsNullOrEmpty(currentInput)) return;
                if (!decimal.TryParse(currentInput, NumberStyles.Number, ci, out var parsed)) return;
                firstOperand = parsed;
                currentInput = "";
                currentOperator = op;
                resultShown = false;
                UpdateDisplay();
                return;
            }

            // Si ya hay primer operando y no hay entrada actual -> cambiar operador
            if (string.IsNullOrEmpty(currentInput))
            {
                currentOperator = op;
                return;
            }

            // Si hay ambos, calcular encadenando
            if (!decimal.TryParse(currentInput, NumberStyles.Number, ci, out var second)) return;
            try
            {
                firstOperand = Compute(firstOperand.Value, second, currentOperator.Value);
                // Mostrar resultado parcial y preparar siguiente operación
                txBox_Result.Text = firstOperand.Value.ToString(ci);
                currentInput = "";
                currentOperator = op;
                resultShown = true;
            }
            catch (DivideByZeroException)
            {
                txBox_Result.Text = "Error: división por cero";
                ClearAllState();
            }
        }

        private void Result_Click(object? sender, EventArgs e)
        {
            if (currentOperator == null) return;

            // Si no hay entrada secundaria, intentar usar primer operando como segundo (ej: 5 + = -> 10)
            if (string.IsNullOrEmpty(currentInput))
            {
                currentInput = firstOperand?.ToString(ci) ?? "0";
            }

            if (!decimal.TryParse(currentInput, NumberStyles.Number, ci, out var second)) return;

            try
            {
                decimal left = firstOperand ?? 0m;
                var result = Compute(left, second, currentOperator.Value);
                txBox_Result.Text = result.ToString(ci);

                // Preparar estado para siguiente entrada (permitir continuar operando con resultado)
                currentInput = result.ToString(ci);
                firstOperand = null;
                currentOperator = null;
                resultShown = true;
            }
            catch (DivideByZeroException)
            {
                txBox_Result.Text = "Error: división por cero";
                ClearAllState();
            }
        }

        private void Limp_Click(object? sender, EventArgs e)
        {
            ClearAllState();
            UpdateDisplay();
        }

        private void Elim_Click(object? sender, EventArgs e)
        {
            // Borrar último carácter del input actual
            if (!string.IsNullOrEmpty(currentInput))
            {
                currentInput = currentInput.Length == 1 ? "" : currentInput[..^1];
                if (currentInput == "-" || currentInput == "+") currentInput = "";
                UpdateDisplay();
                return;
            }

            // Si no hay input, eliminar operador pendiente
            if (currentOperator != null)
            {
                currentOperator = null;
                UpdateDisplay();
            }
        }

        private decimal Compute(decimal a, decimal b, char op)
        {
            return op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => b == 0 ? throw new DivideByZeroException() : a / b,
                _ => throw new InvalidOperationException("Operador desconocido")
            };
        }

        private void UpdateDisplay()
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                txBox_Result.Text = currentInput;
            }
            else if (firstOperand != null)
            {
                txBox_Result.Text = firstOperand.Value.ToString(ci);
            }
            else
            {
                txBox_Result.Text = "0";
            }
        }

        private void ClearAllState()
        {
            currentInput = "";
            firstOperand = null;
            currentOperator = null;
            resultShown = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Interfaz_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
