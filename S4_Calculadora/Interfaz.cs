using System.Globalization;
using System;
using System.Windows.Forms;
using System.Drawing;

namespace S4_Calculadora
{
    public partial class Interfaz : Form
    {
        // Estado de la calculadora
        private string currentInput = "";
        private decimal? firstOperand = null;
        private char? currentOperator = null;
        private bool resultShown = false;
        private const int MaxLength = 12; // ✅ Requisito 8: Máximo 12 dígitos
        private readonly CultureInfo ci = CultureInfo.InvariantCulture;

        public Interfaz()
        {
            InitializeComponent();
            WireEvents();
            UpdateDisplay();

            // ✅ NUEVO: Validación de teclado directo (solo números y punto)
            txBox_Result.KeyPress += TxBox_Result_KeyPress;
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

        // ✅ Validar ingreso por teclado
        private void TxBox_Result_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Ignorar todo excepto números o punto
                return;
            }

            if (e.KeyChar == '.' && txBox_Result.Text.Contains("."))
            {
                e.Handled = true; // No permitir dos puntos decimales
            }
        }

        private void Number_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            string digit = btn.Text;

            if (resultShown && currentOperator == null)
            {
                currentInput = "";
                firstOperand = null;
                resultShown = false;
            }

            if (currentInput.Length >= MaxLength) return;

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
                currentInput = "0."; // ✅ Requisito 3: no iniciar con punto
            else
                currentInput += ".";

            UpdateDisplay();
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            char op = btn.Text[0];

            // ✅ Requisito 5: ignorar operadores consecutivos
            if (string.IsNullOrEmpty(currentInput) && firstOperand != null)
                return;

            if (string.IsNullOrEmpty(currentInput) && firstOperand == null)
                return;

            if (firstOperand == null)
            {
                decimal.TryParse(currentInput, NumberStyles.Number, ci, out var parsed);
                firstOperand = parsed;
                currentInput = "";
                currentOperator = op;
                resultShown = false;
                UpdateDisplay();
                return;
            }

            if (!string.IsNullOrEmpty(currentInput))
            {
                if (decimal.TryParse(currentInput, NumberStyles.Number, ci, out var second))
                {
                    try
                    {
                        firstOperand = Compute(firstOperand.Value, second, currentOperator.Value);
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
            }
        }

        private void Result_Click(object? sender, EventArgs e)
        {
            if (currentOperator == null) return;

            if (string.IsNullOrEmpty(currentInput))
                currentInput = firstOperand?.ToString(ci) ?? "0";

            if (!decimal.TryParse(currentInput, NumberStyles.Number, ci, out var second)) return;

            try
            {
                decimal left = firstOperand ?? 0m;
                var result = Compute(left, second, currentOperator.Value);

                // ✅ Con decimal no existe Infinity ni NaN, solo verificamos si hubo overflow o división por cero antes
                txBox_Result.Text = result.ToString(ci);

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
            catch (OverflowException)
            {
                txBox_Result.Text = "Error: resultado demasiado grande";
                ClearAllState();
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

        private void Elim_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                currentInput = currentInput.Length == 1 ? "" : currentInput[..^1];
                if (string.IsNullOrEmpty(currentInput)) txBox_Result.Text = "0"; // ✅ Requisito 9
                else UpdateDisplay();
                return;
            }

            if (currentOperator != null)
            {
                currentOperator = null;
                UpdateDisplay();
            }
        }

        private void Limp_Click(object? sender, EventArgs e)
        {
            ClearAllState();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (!string.IsNullOrEmpty(currentInput))
                txBox_Result.Text = currentInput;
            else if (firstOperand != null)
                txBox_Result.Text = firstOperand.Value.ToString(ci);
            else
                txBox_Result.Text = "0";
        }

        private void ClearAllState()
        {
            currentInput = "";
            firstOperand = null;
            currentOperator = null;
            resultShown = false;
        }
    }
}
