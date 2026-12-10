using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Step6.ValidationAttributes
{
    public class MisardEmailAttribute  : ValidationAttribute
    {
        public override bool IsValid(object? value)   //valid john@gamil.com
        {

            string email = value as string;

            bool isMisardDomain = email?.Split("@")[1] == "misard.com";

            return isMisardDomain;

        }
    }
}
