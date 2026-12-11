using System.Collections;
using Dz10.Exercise_12_1.Interfaces;

namespace Dz10.Exercise_12_1.Models
{
    public partial class BankAccountFactory : IBankAccountFactory
    {
        private Hashtable accounts = new Hashtable();
    }
}
