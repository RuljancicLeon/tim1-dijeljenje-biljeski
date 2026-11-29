const STORAGE_KEY = 'biljeske.student-profile';

const form = document.querySelector('#profile-form');
const view = document.querySelector('#profile-view');
const message = document.querySelector('#form-message');
const heading = document.querySelector('#page-title');
const description = document.querySelector('#card-description');

function readProfile() {
  try {
    return JSON.parse(localStorage.getItem(STORAGE_KEY) || 'null');
  } catch {
    return null;
  }
}

function showProfile(profile) {
  document.querySelector('#profile-view-title').textContent = profile.fullName;
  document.querySelector('#profile-view-email').textContent = profile.email;
  document.querySelector('#profile-view-program').textContent = profile.studyProgram;
  document.querySelector('#profile-avatar').textContent = profile.fullName.trim().charAt(0).toLocaleUpperCase('hr-HR');
  form.hidden = true;
  view.hidden = false;
  heading.textContent = 'Tvoj profil';
  description.textContent = 'Podaci koje si spremio u ovom pregledniku.';
  message.textContent = '';
}

function showForm(profile = null) {
  if (profile) {
    form.elements.fullName.value = profile.fullName;
    form.elements.email.value = profile.email;
    form.elements.studyProgram.value = profile.studyProgram;
  }
  view.hidden = true;
  form.hidden = false;
  heading.textContent = profile ? 'Uredi svoj profil' : 'Izradi svoj profil';
  description.textContent = profile ? 'Ažuriraj podatke na svom profilu.' : 'Unesi osnovne podatke kako bi te kolege prepoznali.';
  form.querySelector('button[type="submit"]').innerHTML = profile ? 'Spremi promjene <span aria-hidden="true">→</span>' : 'Spremi profil <span aria-hidden="true">→</span>';
}

form.addEventListener('submit', (event) => {
  event.preventDefault();
  const profile = {
    fullName: form.elements.fullName.value.trim(),
    email: form.elements.email.value.trim(),
    studyProgram: form.elements.studyProgram.value.trim(),
  };

  if (!profile.fullName || !profile.email || !profile.studyProgram) {
    message.textContent = 'Ispuni sva polja kako bi spremio profil.';
    return;
  }

  if (!form.elements.email.validity.valid) {
    message.textContent = 'Unesi ispravnu e-mail adresu.';
    return;
  }

  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(profile));
    showProfile(profile);
  } catch {
    message.textContent = 'Profil se nije mogao spremiti u ovom pregledniku.';
  }
});

document.querySelector('#edit-profile').addEventListener('click', () => showForm(readProfile()));

const savedProfile = readProfile();
if (savedProfile?.fullName && savedProfile?.email && savedProfile?.studyProgram) showProfile(savedProfile);
