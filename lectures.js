const COURSES_KEY = 'biljeske.courses';
const LECTURES_KEY = 'biljeske.lectures';

const form = document.querySelector('#lecture-form');
const nameInput = document.querySelector('#lecture-name');
const courseSelect = document.querySelector('#course-select');
const message = document.querySelector('#form-message');
const noCoursesNote = document.querySelector('#no-courses');
const lectureList = document.querySelector('#lecture-list');
const noLecturesNote = document.querySelector('#no-lectures');

function readList(key) {
  try {
    const stored = JSON.parse(localStorage.getItem(key) || '[]');
    return Array.isArray(stored) ? stored : [];
  } catch {
    return [];
  }
}

function readCourses() {
  return readList(COURSES_KEY).filter((course) => course && course.id && course.name);
}

function readLectures() {
  return readList(LECTURES_KEY).filter((lecture) => lecture && lecture.id && lecture.name);
}

function createId() {
  if (window.crypto?.randomUUID) return window.crypto.randomUUID();
  return `lecture-${Date.now()}-${Math.random().toString(16).slice(2)}`;
}

function showMessage(text, isSuccess = false) {
  message.textContent = text;
  message.classList.toggle('is-success', isSuccess);
}

function fillCourses(courses) {
  const selected = courseSelect.value;
  courseSelect.innerHTML = '<option value="">Odaberi predmet</option>';
  courses.forEach((course) => {
    const option = document.createElement('option');
    option.value = course.id;
    option.textContent = course.name;
    courseSelect.append(option);
  });
  if (courses.some((course) => course.id === selected)) courseSelect.value = selected;
}

function showLectures(courses) {
  const courseNames = new Map(courses.map((course) => [course.id, course.name]));
  const lectures = readLectures();

  lectureList.innerHTML = '';
  lectures.forEach((lecture) => {
    const item = document.createElement('li');

    const title = document.createElement('strong');
    title.textContent = lecture.name;

    const course = document.createElement('span');
    course.textContent = courseNames.get(lecture.courseId) || 'Predmet nije pronađen';

    item.append(title, course);
    lectureList.append(item);
  });

  noLecturesNote.hidden = lectures.length > 0;
}

function render() {
  const courses = readCourses();
  const hasCourses = courses.length > 0;

  noCoursesNote.hidden = hasCourses;
  form.hidden = !hasCourses;

  fillCourses(courses);
  showLectures(courses);
}

form.addEventListener('submit', (event) => {
  event.preventDefault();

  const courses = readCourses();
  if (courses.length === 0) {
    render();
    return;
  }

  const name = nameInput.value.trim();
  if (!name) {
    showMessage('Unesi naziv predavanja.');
    return;
  }

  const courseId = courseSelect.value;
  if (!courseId || !courses.some((course) => course.id === courseId)) {
    showMessage('Odaberi predmet kojem predavanje pripada.');
    return;
  }

  const lecture = { id: createId(), name, courseId };

  try {
    localStorage.setItem(LECTURES_KEY, JSON.stringify([...readLectures(), lecture]));
  } catch {
    showMessage('Predavanje se nije moglo spremiti u ovom pregledniku.');
    return;
  }

  form.reset();
  showMessage('Predavanje je spremljeno i povezano s predmetom.', true);
  render();
});

render();
