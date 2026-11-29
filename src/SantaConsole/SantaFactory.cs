using SantaConsole.Services;

namespace SantaConsole;

public partial class SantaFactory
{
    private FamilySerializer _familySerializer;
    private IAssignmentService _assignSvc;
    private IStatusService _statusSvc;
    private IStorageService _storageSvc;
    private IMessagingService _messageSvc;

    public SantaController CreateController()
    {
        // create default services
        _familySerializer = new FamilySerializer();
        _storageSvc = _familySerializer;

        _assignSvc = new AssignmentService();

        var statusSvc = new ConsoleStatusService();
        _statusSvc = statusSvc;
        _messageSvc = statusSvc;

        //// try and use twilio
        //try
        //{
        //    var tw = new TwilioService(consoleSvc);
        //    _messageSvc = tw;
        //}
        //catch (TwilioService.BadEnvironmentForTwilioException ex)
        //{
        //    consoleSvc.Info("Unable to configure Twilio, using Debug Console Service");
        //    consoleSvc.Debug(ex.Message);
        //}
        //catch (Exception)
        //{
        //    throw;
        //}

        this.AdjustServices();

        return new SantaController(_familySerializer, _assignSvc, _storageSvc, _messageSvc, _statusSvc);
    }

    /// <summary>Can use partial to override behaviors.</summary>
    partial void AdjustServices();
}
