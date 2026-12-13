function hasRequiredFields(profile) {
  return Boolean(
    profile?.fullName
    && profile?.email
    && profile?.studyProgram,
  );
}

export function createProfileRepository(fetchImpl = fetch) {
  return {
    async load() {
      const response = await fetchImpl('/api/profile');

      if (response.status === 404) {
        return null;
      }

      if (!response.ok) {
        throw new Error('Profil se nije mogao učitati.');
      }

      const profile = await response.json();
      return hasRequiredFields(profile) ? profile : null;
    },

    async save(profile) {
      const response = await fetchImpl('/api/profile', {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(profile),
      });

      if (!response.ok) {
        throw new Error('Profil se nije mogao spremiti.');
      }

      return response.json();
    },
  };
}
