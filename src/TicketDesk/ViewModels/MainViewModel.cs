using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TicketDesk.Models;
using TicketDesk.Services;

namespace TicketDesk.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly TicketRepository _repository = new();

    [ObservableProperty]
    private ObservableCollection<Ticket> tickets = new();

    [ObservableProperty]
    private Ticket? selectedTicket;

    [ObservableProperty]
    private string newClientName = string.Empty;

    [ObservableProperty]
    private string newSubject = string.Empty;

    [ObservableProperty]
    private string newDescription = string.Empty;

    public Array StatusValues => Enum.GetValues(typeof(TicketStatus));

    public MainViewModel()
    {
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var items = await _repository.GetAllAsync();
        Tickets = new ObservableCollection<Ticket>(items);
    }

    [RelayCommand]
    private async Task AddTicketAsync()
    {
        if (string.IsNullOrWhiteSpace(NewClientName) || string.IsNullOrWhiteSpace(NewSubject))
        {
            return;
        }

        var ticket = new Ticket
        {
            ClientName = NewClientName,
            Subject = NewSubject,
            Description = NewDescription,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.Now
        };

        await _repository.AddAsync(ticket);

        NewClientName = string.Empty;
        NewSubject = string.Empty;
        NewDescription = string.Empty;

        await LoadAsync();
    }

    [RelayCommand]
    private async Task SetStatusAsync(string statusName)
    {
        if (SelectedTicket is null) return;
        if (!Enum.TryParse<TicketStatus>(statusName, out var status)) return;

        await _repository.UpdateStatusAsync(SelectedTicket.Id, status);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteSelectedAsync()
    {
        if (SelectedTicket is null) return;

        await _repository.DeleteAsync(SelectedTicket.Id);
        await LoadAsync();
    }
}
