export class API {
  static async fetchProviders(state) {
    const response = await fetch('/api/providers/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ state })
    });

    return await response.json();
  }
}