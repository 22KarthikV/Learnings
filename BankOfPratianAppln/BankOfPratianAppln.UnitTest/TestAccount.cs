using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Principal;

namespace BankOfPratianAppln.UnitTest
{
    

    
    
        public class TestAccount : Account
        {

        public TestAccount(string accNo)
        {
            this.accNo = accNo; // Set read-only field via constructor
        }
        public override string GetAccType() => "TestAccountType";

            public override bool Open() => true;

            public override bool Close() => true;
        }
    

}
