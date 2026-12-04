namespace Bushido.Lib
{
    public static class Idade
    {
        public static int Calcular(DateTime nascimento)
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - nascimento.Year;
            if (nascimento.Date > hoje.AddYears(-idade)) idade--;
            return idade;
        }
    }
}
