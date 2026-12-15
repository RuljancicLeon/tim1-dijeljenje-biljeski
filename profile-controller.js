export function createProfileController({ view, repository, validator }) {
  async function handleSubmit(event) {
    event.preventDefault();

    const profile = view.readForm();
    const errors = validator.validate(profile);

    if (errors.length > 0) {
      view.showMessage(errors[0]);
      return;
    }

    try {
      await repository.save(profile);
      view.showProfile(profile);
    } catch {
      view.showMessage('Profil se nije mogao spremiti na poslužitelju.');
    }
  }

  view.onSubmit(handleSubmit);
  view.onEdit(async () => {
    try {
      view.showForm(await repository.load());
    } catch {
      view.showMessage('Profil se ne može dohvatiti s poslužitelja.');
    }
  });

  async function loadProfile() {
    try {
      const profile = await repository.load();

      if (profile) {
        view.showProfile(profile);
      } else {
        view.showForm();
      }
    } catch {
      view.showForm();
      view.showMessage('Profil se ne može dohvatiti. Pokreni aplikaciju putem Docker Composea.');
    }
  }

  return {
    initialize() {
      void loadProfile();
    },
  };
}
