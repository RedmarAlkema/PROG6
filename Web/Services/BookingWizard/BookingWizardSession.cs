using FestivalTickets.Web.Extensions;
using FestivalTickets.Web.ViewModels;

namespace FestivalTickets.Web.Services.BookingWizard;

public sealed class BookingWizardSession
{
    private const string SessionKey = "BookingWizard";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BookingWizardSession(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public BookingWizardState Current =>
        Session.GetJson<BookingWizardState>(SessionKey) ?? new BookingWizardState();

    public void Start(int festivalId)
    {
        Save(new BookingWizardState { FestivalId = festivalId });
    }

    public void Save(BookingWizardState state)
    {
        Session.SetJson(SessionKey, state);
    }

    public void Clear()
    {
        Session.Remove(SessionKey);
    }

    private ISession Session => _httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("No active HTTP session is available.");
}
