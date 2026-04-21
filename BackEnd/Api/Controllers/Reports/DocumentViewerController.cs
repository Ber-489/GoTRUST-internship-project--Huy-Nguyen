namespace EduPay.Api.Controllers.Reports;

[Route("DXXRDV")]
[ApiExplorerSettings(IgnoreApi = true)]
public class DocumentViewerController : WebDocumentViewerController
{
    public DocumentViewerController(IWebDocumentViewerMvcControllerService controllerService)
        : base(controllerService)
    {
    }
}