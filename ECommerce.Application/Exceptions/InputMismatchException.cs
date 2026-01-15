using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Exceptions
{
    public class InputMismatchException : Exception
    {
        public InputMismatchException(string? message) : base(message)
        {
        }
    }
}
