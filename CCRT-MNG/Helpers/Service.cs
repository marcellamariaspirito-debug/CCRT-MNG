using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CCRT_MNG.Helpers
{
    public interface IService
    {
        bool ValidateTextOnlyLettersNumbers(string text, out ICollection<string> validationErrors);
        bool ValidateTextOnlyLetters(string text, out ICollection<string> validationErrors);

        bool ValidateNumGreaterThanZero(int number, out ICollection<string> validationErrors);
        bool ValidateDifferentFromNA(string text, out ICollection<string> validationErrors);
        double? ExtractLastNumber(string input);
    }

    public class Service : IService
    {
        public bool ValidateTextOnlyLettersNumbers(string text, out ICollection<string> validationErrors)
        {
            validationErrors = new List<string>();
            //int count = 0;
            //using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[0].ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Users] WHERE Username = @Username", conn);
            //    cmd.Parameters.Add("@Username", SqlDbType.VarChar);
            //    cmd.Parameters["@Username"].Value = username;
            //    conn.Open();
            //    count = (int)cmd.ExecuteScalar();
            //}

            //if (count > 0)
            //    validationErrors.Add("The supplied username is already in use. Please choose another one.");

            //* Verifying that length of username */
            /*if (username.Length > 10 || username.Length < 4)
                validationErrors.Add("Nome Protocollo deve essere tra 4 e 10 caratteri.");

            if ( username.Length < 4)
                validationErrors.Add("Sto facendo una prova");*/

            /* Verifying that the username contains only letters */
            /*if (!Regex.IsMatch(username, @"^[a-zA-Z]+$"))
             // @"^[a-zA-Z0-9\_]+$"
                validationErrors.Add("Nome protocollo può contenere solo caratteri alfabetici (a-z, A-Z).");*/

            if (text == String.Empty || !Regex.IsMatch(text, @"^[a-zA-Z0-9]+$"))
            {
                //validationErrors.Add("Questo campo non può essere vuoto");
                validationErrors.Add("Controlla il tooltip per inserire il parametro correttamente");
            }

            return validationErrors.Count == 0;
        }

        public bool ValidateTextOnlyLetters(string text, out ICollection<string> validationErrors)
        {
            validationErrors = new List<string>();

            if (text == String.Empty || !Regex.IsMatch(text, @"^[a-zA-Z]+$"))
            {
                //validationErrors.Add("Questo campo non può essere vuoto");
                validationErrors.Add("Controlla il tooltip per inserire il parametro correttamente");
            }

            return validationErrors.Count == 0;
        }

        public bool ValidateNumGreaterThanZero(int number, out ICollection<string> validationErrors)
        {
            validationErrors = new List<string>();

            if (number <= 0)
            {
                //validationErrors.Add("Questo campo non può essere vuoto");
                validationErrors.Add("Controlla il tooltip per inserire il parametro correttamente");
            }

            return validationErrors.Count == 0;
        }
        public bool ValidateDifferentFromNA(string text, out ICollection<string> validationErrors)
        {
            validationErrors = new List<string>();

            if (text == "N/A")
            {
                //validationErrors.Add("Questo campo non può essere vuoto");
                validationErrors.Add("Controlla il tooltip per inserire il parametro correttamente");
            }

            return validationErrors.Count == 0;
        }

        public double? ExtractLastNumber(string input)
        {
            MatchCollection matches = Regex.Matches(input, @"[-+]?\d*\.?\d+");

            if (matches.Count > 0)
            {
                string lastNumberStr = matches[matches.Count - 1].Value;
                if (double.TryParse(lastNumberStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                {
                    return result;
                }
            }
            return null; // Nessun numero trovato }
        }
    }
}
