using System.Collections;
using BankLibrary.Interfaces;

namespace BankLibrary.Models
{
    public partial class BankAccountFactory : IBankAccountFactory
    {
        private Hashtable accounts = new Hashtable();
    }
}
