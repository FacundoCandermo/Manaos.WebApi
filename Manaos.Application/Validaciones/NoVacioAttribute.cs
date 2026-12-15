using System.ComponentModel.DataAnnotations;

namespace Manaos.Application.Validaciones
{
    // Para campos opcionales: se acepta null, pero no un texto vacio o con solo espacios
    public class NoVacioAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is string texto)
            {
                return texto.Trim().Length > 0;
            }
            return true;
        }
    }
}
