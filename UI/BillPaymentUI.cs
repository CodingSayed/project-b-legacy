using ConsoleApp2.Core.Logic;

namespace ConsoleApp2.UI
{
    public class BillPaymentUI
    {
        private readonly BillPayment _billPayment;

        public BillPaymentUI(Start start)
        {
            _billPayment = new BillPayment(start);
        }

        public void BillPaymentFlow()
        {
            _billPayment.CheckIfPaymentIsFalse();
        }
    }
}
