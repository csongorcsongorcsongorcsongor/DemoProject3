using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using DemoProject3.Models;

namespace DemoProject3.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private MainModel _model; 

    public string NameInput { get; set; }
    public string EmailInput { get; set; }
    public int AgeInput { get; set; }
    public string JobInput { get; set; }

    public ObservableCollection<Person> People { get; set; }

    public RelayCommand AddPersonCommand { get; set; }
    public RelayCommand SaveCommand { get; set; }
    public RelayCommand LoadCommand { get; set; }

    public event EventHandler<PersonEventArgs> ChangeView;
    public event EventHandler BackToMainView;

    public event EventHandler SaveEvent;
    public event EventHandler LoadEvent;

    public MainViewModel(MainModel model) 
    {
        _model = model;
        _model.PersonCreated += _model_PersonCreated;
        People = new ObservableCollection<Person>();
        AddPersonCommand = new RelayCommand(AddPerson);
        /*
        SaveCommand = new RelayCommand(() => { _model.Save("a"); });
         * LoadCommand = new RelayCommand(
            async () => {
                List<Person> newPeople = await _model.Load("a");
                foreach (Person p in newPeople)
                {
                    p.RemoveCommand = new RelayCommand(() => { People.Remove(p); });

                    p.BackCommand = new RelayCommand(
                        () => { BackToMainView.Invoke(this, EventArgs.Empty); });

                    p.DescriptionCommand = new RelayCommand(
                        () => { ChangeView?.Invoke(this, new PersonEventArgs(p)); });
                    People.Add(p); 
                }
            });
        */
        SaveCommand = new RelayCommand(() => { SaveEvent?.Invoke(this, EventArgs.Empty); });
        LoadCommand = new RelayCommand(() => { LoadEvent?.Invoke(this, EventArgs.Empty); });
        _model.GeneratePerson(100);
        
    }

    private void _model_PersonCreated(object? sender, PersonEventArgs e)
    {
        Person jani = new Person(e.Person.Name, e.Person.Email, e.Person.Age, e.Person.Job);
        jani.RemoveCommand = new RelayCommand(
            () => { People.Remove(jani); _model.removePerson(jani); });

        jani.DescriptionCommand = new RelayCommand(
            () => { ChangeView?.Invoke(this, new PersonEventArgs(jani)); });

        jani.BackCommand = new RelayCommand(
           () => { BackToMainView.Invoke(this, new EventArgs()); });
        People.Add(jani);
    }

    private void AddPerson()
    {
        Person jani = new Person(NameInput, EmailInput, AgeInput, JobInput);
        jani.RemoveCommand = new RelayCommand(
            () => { People.Remove(jani); _model.removePerson(jani);  });

        jani.DescriptionCommand = new RelayCommand(
            () => { ChangeView?.Invoke(this, new PersonEventArgs(jani)); });

        jani.BackCommand = new RelayCommand(
           () => { BackToMainView.Invoke(this, new EventArgs()); } );
        People.Add(jani);
    }
}
