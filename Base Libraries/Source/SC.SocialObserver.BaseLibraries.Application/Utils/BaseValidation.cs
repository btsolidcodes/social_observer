namespace SC.SocialObserver.BaseLibraries.Application.Utils
{
    /// <summary>
    /// The internal static class that holds the base common validations methods.
    /// </summary>
    public static class BaseValidation
    {
        /// <summary>
        /// The static method for validating a CPF serial number.
        /// </summary>
        /// <param name="cpf">The CPF for validation.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if it is a valid CPF, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if it is an invalid CPF.</description>
        /// </item>
        /// </list>
        /// </returns>
        public static bool ValidateCPF(string cpf)
        {
            cpf = BaseFormatTools.CleanSerialNumber(cpf);

            int[] firstMulti = [10, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] secondMulti = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

            if (cpf.Length != 11)
                return false;

            for (int j = 0; j < 10; j++)
                if (j.ToString().PadLeft(11, char.Parse(j.ToString())) == cpf)
                    return false;

            string tempCpf = cpf.Substring(0, 9);
            int sum = 0;

            for (int i = 0; i < 9; i++)
                sum += int.Parse(tempCpf[i].ToString()) * firstMulti[i];

            int remainder = sum % 11;
            if (remainder < 2)
                remainder = 0;
            else
                remainder = 11 - remainder;

            string digit = remainder.ToString();
            tempCpf = tempCpf + digit;
            sum = 0;
            for (int i = 0; i < 10; i++)
                sum += int.Parse(tempCpf[i].ToString()) * secondMulti[i];

            remainder = sum % 11;
            if (remainder < 2)
                remainder = 0;
            else
                remainder = 11 - remainder;

            digit = digit + remainder.ToString();

            return cpf.EndsWith(digit);
        }

        /// <summary>
        /// The static method for validating a CNPJ serial number.
        /// </summary>
        /// <param name="cnpj">The CNPJ for validation.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if it is a valid CNPJ, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if it is an invalid CNPJ.</description>
        /// </item>
        /// </list>
        /// </returns>
        public static bool ValidateCNPJ(string cnpj)
        {
            cnpj = BaseFormatTools.CleanSerialNumber(cnpj);

            if (cnpj.Length != 14)
                return false;

            bool repeteadChars = true;
            for (int i = 0; i < 14; i++)
                if (!cnpj[0].ToString().Equals(cnpj[i].ToString()))
                    repeteadChars = false;
            if (repeteadChars)
                return false;

            int[] firstSeries = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] secondSeries = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int sum = 0;
            int remainder = 0;

            string chars12 = cnpj.Substring(0, 12);
            for (int i = 0; i < 12; i++)
                sum += int.Parse(chars12[i].ToString()) * firstSeries[i];
            remainder = sum % 11;

            if (remainder < 2)
                remainder = 0;
            else
                remainder = 11 - remainder;

            string newChars = chars12 + remainder.ToString();

            sum = 0;
            for (int i = 0; i < 13; i++)
                sum += int.Parse(newChars[i].ToString()) * secondSeries[i];
            remainder = sum % 11;

            if (remainder < 2)
                remainder = 0;
            else
                remainder = 11 - remainder;

            string finalChars = newChars + remainder.ToString();

            if (cnpj.Equals(finalChars))
                return true;

            return false;
        }
    }
}
