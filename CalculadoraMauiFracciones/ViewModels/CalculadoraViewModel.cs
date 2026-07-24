using CalculadoraMauiFracciones.Helpers;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CalculadoraMauiFracciones.ViewModels;

public class CalculadoraViewModel : INotifyPropertyChanged
{
    private double primerNumero;
    private double segundoNumero;

    private string operadorActual = string.Empty;

    private bool operacionPendiente;
    private bool resultadoMostrado;

    private string display = "0";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Display
    {
        get => display;

        set
        {
            if (display == value)
            {
                return;
            }

            display = value;
            OnPropertyChanged();
        }
    }

    public ICommand NumberCommand { get; }

    public ICommand OperatorCommand { get; }

    public ICommand EqualsCommand { get; }

    public ICommand ClearCommand { get; }

    public CalculadoraViewModel()
    {
        NumberCommand = new RelayCommand<string>(OnNumber);

        OperatorCommand = new RelayCommand<string>(OnOperator);

        EqualsCommand = new RelayCommand(OnEquals);

        ClearCommand = new RelayCommand(OnClear);
    }

    private void OnNumber(string numero)
    {
        if (numero == ".")
        {
            AgregarPuntoDecimal();
            return;
        }

        if (Display == "0" || operacionPendiente || resultadoMostrado)
        {
            Display = numero;
            operacionPendiente = false;
            resultadoMostrado = false;
        }
        else
        {
            Display += numero;
        }
    }

    private void AgregarPuntoDecimal()
    {
        if (operacionPendiente || resultadoMostrado)
        {
            Display = "0.";
            operacionPendiente = false;
            resultadoMostrado = false;
            return;
        }

        if (!Display.Contains('.'))
        {
            Display += ".";
        }
    }

    private void OnOperator(string operador)
    {
        if (!IntentarObtenerNumero(Display, out double numero))
        {
            Display = "Error";
            return;
        }

        primerNumero = numero;
        operadorActual = operador;
        operacionPendiente = true;
        resultadoMostrado = false;
    }

    private void OnEquals()
    {
        if (string.IsNullOrWhiteSpace(operadorActual))
        {
            return;
        }

        if (!IntentarObtenerNumero(Display, out segundoNumero))
        {
            Display = "Error";
            return;
        }

        double resultado;

        switch (operadorActual)
        {
            case "+":
                resultado = primerNumero + segundoNumero;
                break;

            case "-":
                resultado = primerNumero - segundoNumero;
                break;

            case "×":
                resultado = primerNumero * segundoNumero;
                break;

            case "÷":
                if (segundoNumero == 0)
                {
                    Display = "Error";
                    ReiniciarOperacion();
                    return;
                }

                resultado = primerNumero / segundoNumero;
                break;

            default:
                return;
        }

        Display = resultado.ToString(
            "0.##########",
            CultureInfo.InvariantCulture);

        primerNumero = resultado;
        operadorActual = string.Empty;
        operacionPendiente = false;
        resultadoMostrado = true;
    }

    private void OnClear()
    {
        Display = "0";

        primerNumero = 0;
        segundoNumero = 0;

        operadorActual = string.Empty;

        operacionPendiente = false;
        resultadoMostrado = false;
    }

    private void ReiniciarOperacion()
    {
        primerNumero = 0;
        segundoNumero = 0;

        operadorActual = string.Empty;

        operacionPendiente = false;
        resultadoMostrado = true;
    }

    private static bool IntentarObtenerNumero(
        string texto,
        out double numero)
    {
        return double.TryParse(
            texto,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out numero);
    }

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}