using BuisnessLayer.helpers;
using BuisnessLayer.models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuisnessLayer
{
    public class MessageFilter
    {
        private readonly MatchResult _matchingResult;

        public MessageFilter(MatchResult matchingResult)
        {
            _matchingResult = matchingResult;
        }

        public bool IsFit()
        {
            try
            {
                ValidationHelper.ValidateObject(this);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

            return _matchingResult.MatchPercentage >= 65;
        }
    }
}
