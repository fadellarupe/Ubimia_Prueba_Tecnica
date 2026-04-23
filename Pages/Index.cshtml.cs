using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ubimia.Pages;

public class IndexModel : PageModel
{
    public string ResultadoFactorial { get; set; } = "";
    public string ClaseFactorial { get; set; } = "";
    public string ResultadoOrden { get; set; } = "";
    public string ClaseOrden { get; set; } = "";

    private static long CalcularFactorial(int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException("n",
                "El factorial no está definido para números negativos.");

        if (n > 20)
            throw new OverflowException(
                "El valor máximo soportado es 20 (20! excede la capacidad de Int64).");

        if (n == 0 || n == 1)
            return 1;
        // Formula
        long resultado = 1;
        for (int i = 2; i <= n; i++)
            resultado *= i;

        return resultado;
    }

    private static int[] OrdenarBurbuja(int[] numeros)
    {
        if (numeros == null || numeros.Length == 0)
            throw new ArgumentException("El arreglo no puede estar vacío.");

        int[] arr = (int[])numeros.Clone();
        int n = arr.Length;

        // Ordenamiento burbuja
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        return arr;
    }

    public void OnPost(string? action)
    {
        if (action == "factorial")
        {
            CalcularFactorialAction();
        }
        else if (action == "ordenar")
        {
            OrdenarAction();
        }
    }

    private void CalcularFactorialAction()
    {
        ClaseFactorial = "resultado";
        try
        {
            string input = Request.Form["txtNumero"].ToString().Trim();

            if (string.IsNullOrEmpty(input))
                throw new FormatException("Ingrese un número antes de calcular.");

            int numero = int.Parse(input);
            long factorial = CalcularFactorial(numero);

            ResultadoFactorial = $"{numero}! = {factorial:N0}";
        }
        catch (FormatException)
        {
            ClaseFactorial = "error";
            ResultadoFactorial = "Error: el valor ingresado no es un número entero válido.";
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ClaseFactorial = "error";
            ResultadoFactorial = $"Error: {ex.Message}";
        }
        catch (OverflowException ex)
        {
            ClaseFactorial = "error";
            ResultadoFactorial = $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            ClaseFactorial = "error";
            ResultadoFactorial = $"Error inesperado: {ex.Message}";
        }
    }

    private void OrdenarAction()
    {
        ClaseOrden = "resultado";
        try
        {
            string[] campos = { "txtN1", "txtN2", "txtN3", "txtN4", "txtN5" };
            int[] numeros = new int[5];

            for (int i = 0; i < campos.Length; i++)
            {
                string val = Request.Form[campos[i]].ToString().Trim();
                if (string.IsNullOrEmpty(val))
                    throw new FormatException(
                        $"El campo #{i + 1} está vacío. Complete los 5 números.");

                numeros[i] = int.Parse(val);
            }

            int[] ordenados = OrdenarBurbuja(numeros);

            ResultadoOrden = "Ordenados (menor → mayor): " +
                string.Join(" < ", ordenados);
        }
        catch (FormatException ex)
        {
            ClaseOrden = "error";
            ResultadoOrden = $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            ClaseOrden = "error";
            ResultadoOrden = $"Error inesperado: {ex.Message}";
        }
    }
}
