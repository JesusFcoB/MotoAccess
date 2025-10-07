using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Library
{
    public class TextBoxEvent
    {
        public void textKeyPress(KeyPressEventArgs e)
        {
            // Permitir letras y acentos
            if (char.IsLetter(e.KeyChar) || e.KeyChar == 'ñ' || e.KeyChar == 'Ñ')
            { e.Handled = false;    }
            // Bloquear ENTER
            else if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {    e.Handled = true; }
            // Permitir teclas de control como Backspace
            else if (char.IsControl(e.KeyChar))
            {   e.Handled = false;  }
            //Permitir espacios
            else if (char.IsSeparator(e.KeyChar))
            { e.Handled = false;   }
            else
            {      e.Handled = true; // Bloquear cualquier otra tecla
            }

        }

        public void passwordKeyPress(KeyPressEventArgs e)
        {
            // Bloquear ENTER
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                e.Handled = true;
            }
            // Bloquear espacios
            else if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
            // Bloquear letras acentuadas y ñ/Ñ
            else if ("áéíóúÁÉÍÓÚñÑ".Contains(e.KeyChar))
            {
                e.Handled = true;
            }
            // Permitir letras (sin tildes ni ñ), números y caracteres especiales
            else if (char.IsLetterOrDigit(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = false;
            }
            // Permitir backspace y otras teclas de control
            else if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }


        public bool comprobarFormatoEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }


    }
}
