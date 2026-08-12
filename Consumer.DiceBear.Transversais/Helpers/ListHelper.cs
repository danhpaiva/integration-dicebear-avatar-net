using System.Text.RegularExpressions;

namespace Consumer.DiceBear.Transversais.Helpers;

public static class ListHelper
{
    /// <summary>
    /// Verifica se a Lista é nula ou se é vazia.
    /// </summary>
    /// <returns>Retorna true caso a lista é nula ou vazia.</returns>
    public static bool IsNullOrNotAny<T>(this IEnumerable<T> list, Func<T, bool>? filter = null)
    {
        if (list is null) return true;
        return !list.Any(filter ?? (x => true));
    }

    public static string? FormataTelefoneMovel(this List<string> telefones)
    {
        try
        {
            string padraoCelular = @"^[1-9]{2}[6-9]\d{8}$";

            foreach (string telefone in telefones)
            {
                if (telefone != null)
                {
                    string numeroLimpo = Regex.Replace(telefone, @"\D", "");

                    if (Regex.IsMatch(numeroLimpo, padraoCelular))
                    {
                        return numeroLimpo;
                    }
                }
            }
            return null;
        }
        catch (Exception)
        {
            throw;
        }
    }
}