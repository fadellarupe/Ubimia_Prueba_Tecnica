using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class FactorialModel : PageModel
{
    [BindProperty]
    public int? Numero { get; set; }
    public string? Resultado { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (Numero == null || Numero < 0)
        {
            Resultado = "Por favor, ingrese un número válido.";
            return;
        }
        try
        {
            Resultado = Factorial(Numero.Value).ToString();
        }
        catch (OverflowException)
        {
            Resultado = "El número es demasiado grande.";
        }
    }

    private long Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        checked
        {
            return n * Factorial(n - 1);
        }
    }
}
