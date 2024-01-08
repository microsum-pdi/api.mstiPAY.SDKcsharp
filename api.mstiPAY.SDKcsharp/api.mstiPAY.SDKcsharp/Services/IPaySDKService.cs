using api.mstiPAY.SDKcsharp.Services.Interfaces;

namespace api.mstiPAY.SDKcsharp.Services
{
    public interface IPaySDKService
    {
        IPaySDKAcessoriosService PAYSDKAcessoriosService();
        IPaySDKBoletoBancarioService PAYSDKBoletoBancarioService();
        IPaySDKCartaoOnlineCreditoService PAYSDKCartaoOnlineCreditoService();
        IPaySDKCartaoOnlineDebitoService PAYSDKCartaoOnlineDebitoService();
        IPaySDKCartaoPinpadBluetoothService PAYSDKCartaoPinpadBluetoothService();
        IPaySDKCartaoPinpadUSBService PAYSDKCartaoPinpadUSBService(); 
        IPaySDKCartaoPinpadWiFiService PAYSDKCartaoPinpadWiFiService();
        IPaySDKConfiguracoesService PAYSDKConfiguracoesAmbienteService();
        IPaySDKExtratoBancarioService PAYSDKExtratoBancarioService();
        IPaySDKGatewayService PAYSDKGatewayService();
        IPaySDKPagamentoLinkService PAYSDKPagamentoLinkService();
        IPaySDKStatusServicoService PAYSDKStatusServicoService();
        IPaySDKTransferenciaBancariaService PAYSDKTransferenciaBancariaService(); 
    }
}