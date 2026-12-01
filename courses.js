// Dogovoreni ključevi i strukture (usklađeno s KAN-12):
// biljeske.courses:  [{ id, name }]
// biljeske.lectures: [{ id, name, courseId }]
const COURSES_KEY = 'biljeske.courses';
const LECTURES_KEY = 'biljeske.lectures';

const form = document.querySelector('#course-form');
const message = document.querySelector('#course-message');
const list = document.querySelector('#courses-list');
const emptyNote = document.querySelector('#courses-empty');
const lecturesPanel = document.querySelector('#lectures-panel');
const lecturesTitle = document.querySelector('#lectures-title');
const lecturesList = document.querySelector('#lectures-list');
const lecturesEmpty = document.querySelector('#lectures-empty');

let selectedCourseId = null;

function readList(key) {
  try {
    const value = JSON.parse(localStorage.getItem(key) || '[]');
    return Array.isArray(value) ? value : [];
  } catch {
    return [];
  }
}

function createId() {
  if (window.crypto?.randomUUID) return crypto.randomUUID();
  return Date.now().toString(36) + Math.random().toString(36).slice(2, 8);
}

// KAN-13, kriterij 1: prikazan je popis predmeta
function renderCourses() {
  const courses = readList(COURSES_KEY);

  list.replaceChildren();
  emptyNote.hidden = courses.length > 0;

  courses.forEach((course) => {
    const item = document.createElement('li');
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'course-button';
    button.textContent = course.name;
    button.setAttribute('aria-pressed', String(course.id === selectedCourseId));
    button.addEventListener('click', () => {
      selectedCourseId = course.id;
      renderCourses();
    });
    item.append(button);
    list.append(item);
  });

  renderLectures(courses.find((course) => course.id === selectedCourseId));
}

// KAN-13, kriterij 2: za odabrani predmet prikazana su njegova predavanja
function renderLectures(course) {
  lecturesPanel.hidden = !course;
  if (!course) return;

  const lectures = readList(LECTURES_KEY).filter((lecture) => lecture.courseId === course.id);

  lecturesTitle.textContent = `Predavanja: ${course.name}`;
  lecturesList.replaceChildren();
  lecturesEmpty.hidden = lectures.length > 0;

  lectures.forEach((lecture) => {
    const item = document.createElement('li');
    item.textContent = lecture.name;
    lecturesList.append(item);
  });
}

// KAN-11: stvaranje i spremanje predmeta
form.addEventListener('submit', (event) => {
  event.preventDefault();
  const name = form.elements.courseName.value.trim();

  if (!name) {
    message.textContent = 'Unesi naziv predmeta.';
    return;
  }

  try {
    const courses = readList(COURSES_KEY);
    courses.push({ id: createId(), name });
    localStorage.setItem(COURSES_KEY, JSON.stringify(courses));
    form.reset();
    message.textContent = '';
    renderCourses();
  } catch {
    message.textContent = 'Predmet se nije mogao spremiti u ovom pregledniku.';
  }
});

renderCourses();
