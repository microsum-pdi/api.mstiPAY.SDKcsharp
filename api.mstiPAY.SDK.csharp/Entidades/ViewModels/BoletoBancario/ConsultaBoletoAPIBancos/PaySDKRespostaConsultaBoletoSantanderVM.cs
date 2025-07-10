using System.Runtime.InteropServices;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels.BoletoBancario.ConsultaBoletoAPIBancos
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PaySDKRespostaConsultaBoletoSantanderVM
    {
        public string ReturnCode { get; set; }
        
        public string DocumentNumber { get; set; }
        
        public string BeneficiaryCode { get; set; }
        
        public string BankNumber { get; set; }
        
        public string ClientNumber { get; set; }
        
        public string DueDate { get; set; }
        
        public string NominalValue { get; set; }
        
        public string IssueDate { get; set; }
        
        public string ParticipantCode { get; set; }
        
        public string Status { get; set; }
        
        public string StatusComplement { get; set; }
        
        public string InterestValue { get; set; }
        
        public string DiscountValue { get; set; }
        
        public string DeductionValue { get; set; }
        
        public string PaidValue { get; set; }
        
        public BankslipData BankslipData { get; set; }
        
        public PayerData PayerData { get; set; }
        
        public GuarantorData GuarantorData { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class BankslipData
    {
        public int Portfolio { get; set; }
        
        public int Modality { get; set; }
        
        public int Branch { get; set; }
        
        public string AccountNumber { get; set; }
        
        public string ProcessingDate { get; set; }
        
        public string EntryDate { get; set; }
        
        public string ProtestDescription { get; set; }
        
        public int ProtestQuantityDays { get; set; }
        
        public string WriteOffIndicativeDescription { get; set; }
        
        public int WriteOffQuantityDays { get; set; }
        
        public string DocumentKind { get; set; }
        
        public string Currency { get; set; }
        
        public string CurrencyQuantity { get; set; }
        
        public string DdaPayerIndicative { get; set; }
        
        public string Warranty { get; set; }
        
        public string PaymentType { get; set; }
        
        public string ValueOrPercentageIndicative { get; set; }
        
        public int MinValueOrPercentage { get; set; }
        
        public int MaxValueOrPercentage { get; set; }
        
        public int ParcelsQuantity { get; set; }
        
        public int PaidParcelsQuantity { get; set; }
        
        public int AmountReceived { get; set; }
        
        public int InterestPercentage { get; set; }
        
        public int IofPercentage { get; set; }
        
        public string DigitableLine { get; set; }
        
        public string BarCode { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class PayerData
    {
        public int PayerDocumentType { get; set; }
        
        public string PayerDocumentNumber { get; set; }
        
        public string PayerName { get; set; }
        
        public string PayerAddress { get; set; }
                
        public string PayerNeighborhood { get; set; }
        
        public string PayerZipCode { get; set; }
        
        public string PayerCounty { get; set; }
        
        public string PayerStateAbbreviation { get; set; }
        
        public string PayerEmail { get; set; }
    }

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    public class GuarantorData
    {
        public int GuarantorDocumentType { get; set; }
        
        public string GuarantorDocumentNumber { get; set; }
        
        public string GuarantorName { get; set; }
    }
}
