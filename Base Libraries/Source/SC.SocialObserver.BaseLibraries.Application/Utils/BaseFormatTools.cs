using System.Text;

namespace SC.SocialObserver.BaseLibraries.Application.Utils
{
    /// <summary>
    /// A class that assembles the most common and universal format toos.
    /// </summary>
    public static class BaseFormatTools
    {
        /// <summary>
        /// The static method for retrieving a text that is located between 02 "consecutive" chars.
        /// </summary>
        /// <param name="text">The text to be treated.</param>
        /// <param name="first">The first char.</param>
        /// <param name="second">The second char.</param>
        /// <returns>A <see cref="string"/> object extract from the original text.</returns>
        public static string RetrieveTextBetweenChars(string text, char first, char second)
        {
            try
            {
                string formatingText = text.Split(first)[1];
                formatingText = formatingText.Split(second)[0];
                return formatingText;
            }
            catch
            {
                return text;
            }
        }

        /// <summary>
        /// The static method for cleaning a serial number from special characters.
        /// </summary>
        /// <param name="serialNumber">The serial number to be treated.</param>
        /// <returns>A <see cref="string"/> for the clean serial number.</returns>
        public static string CleanSerialNumber(string serialNumber)
        {
            StringBuilder cleanSerialNumber = new();

            foreach (char item in serialNumber)
                if (char.IsNumber(item))
                    cleanSerialNumber.Append(item);

            return cleanSerialNumber.ToString();
        }

        /// <summary>
        /// The static method for cleaning a phone number from special characters, except the plus sign.
        /// </summary>
        /// <param name="phoneNumber">The phone number to be treated.</param>
        /// <returns>A <see cref="string"/> for the clean phone number.</returns>
        public static string CleanPhoneNumber(string phoneNumber)
        {
            return CleanSerialNumber(phoneNumber);
        }

        /// <summary>
        /// The static method for formatting CPFs serial numbers.
        /// </summary>
        /// <param name="cpf">The formatting CPF.</param>
        /// <returns>A <see cref="string"/> for the formatted CPF.</returns>
        public static string FormatCPF(string cpf)
        {
            if (!string.IsNullOrWhiteSpace(cpf) && cpf.Length == 11)
            {
                StringBuilder sbCpf = new(cpf.Substring(0, 3));
                sbCpf.Append('.');
                sbCpf.Append(cpf.Substring(3, 3));
                sbCpf.Append('.');
                sbCpf.Append(cpf.Substring(6, 3));
                sbCpf.Append('-');
                sbCpf.Append(cpf.Substring(9, 2));
                return sbCpf.ToString();
            }
            return cpf;
        }

        /// <summary>
        /// The static method of formatting a CNPJ consisting only of numbers in a CNPJ according to the codes.
        /// </summary>
        /// <param name="cnpj">The CNPJ to be formatted.</param>
        /// <returns>An object of type <see cref="string"/> for the formatted CNPJ.</returns>
        public static string FormatCNPJ(string cnpj)
        {
            StringBuilder sbCnpj = new();

            for (int i = 0; i < cnpj.Length; i++)
            {
                if (i == 2 || i == 5)
                    sbCnpj.Append('.');
                else if (i == 8)
                    sbCnpj.Append('/');
                else if (i == 12)
                    sbCnpj.Append('-');

                sbCnpj.Append(cnpj[i]);
            }

            return sbCnpj.ToString();
        }
    }
}
