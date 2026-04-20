import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

import { SceneManager } from './scene.js';
import { Character } from './character.js';
import { UIManager } from './ui.js';
import { API } from './api.js';

// The main class for the web app
class WebApp {
  constructor() {
    this.canvas = document.getElementById('threeCanvas');

    // Creates scene, character and UI objects for the web app
    this.scene = new SceneManager(this.canvas);
    this.character = new Character(this.scene.scene, this.scene.camera);
    this.ui = new UIManager();

    // Creates a three.js loader object for loading models
    this.loader = new GLTFLoader();

    // Our list of providers
    this.groupedProviders = {};

    this.currentPage = 1;   // Initialize provider list page to 1
    this.pageSize = 10;     // Initialize page size to 10

    this.init();            // Initialize model, events, and start animation
  }

  // Initialize model, events, start animation
  init() {
    this.loadModel();
    this.bindEvents();
    this.animate();

    this.character.welcome();
  }

  // Loads 3d model and assigns it to character object
  loadModel() {
    this.loader.load('/models/Pearlie.glb', (gltf) => {
      this.character.setModel(gltf);
    });
  }

  // Binds events for search button, resizing window, and changing providers page
bindEvents() {
  const sendBtn = document.getElementById('sendBtn');
  const input = document.getElementById('input');
  const closeBtn = document.getElementById('closePanelBtn');

  sendBtn.addEventListener('click', () => this.handleSearch());

  // allows user to send message via enter (but not with shift)
  input.addEventListener('keydown', (e) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      this.handleSearch();
    }
  });

  closeBtn.addEventListener('click', () => {
    this.ui.hidePanel();
    this.character.move(0.5, 0.5); // return to center
  });

  window.addEventListener('resize', () => this.scene.resize());

  window.addEventListener('pageChange', (e) => {
    this.currentPage = e.detail;
    this.renderProviders();
  });

  document.getElementById('pageSize')
    .addEventListener('change', (e) => {
      this.pageSize = parseInt(e.target.value, 10);
      this.currentPage = 1;
      this.renderProviders();
      })
}

  // Gets contents of user input and does API call to get providers based on user input
  async handleSearch() {
    const query = document.getElementById('input').value.trim();
    if (!query) return;

    this.character.showSpeech(`Lets see if I can help you with that today...`);
    this.ui.showPanel();
    this.character.move(0.1, 0.6);

    const data = await API.fetchProviders(query);

    this.groupedProviders = this.groupProviders(data);
    this.currentPage = 1;

    this.renderProviders();

    document.getElementById('input').value = '';
  }

  // Takes the raw provider data and groups the relevant data
  groupProviders(raw) {
    // raw is now an array of addresses with provider info
    return raw.map(a => ({
      address: a.address_1,
      address_2: a.address_2,
      city: a.city,
      state: a.state,
      zip: a.zip,
      phone: a.phone,
      distance : a.distance,
      provider: {
        name: `${a.provider.name.first} ${a.provider.name.last}`,
        npi: a.provider.npi,
        type: a.provider.type,
        specialty: a.provider.specialty?.join(', ') || ''
      }
    }));
  }

  // Passes the grouped providers and page data to the ui render method
  renderProviders() {
    this.ui.renderProviders(
      this.groupedProviders,
      this.currentPage,
      this.pageSize
    );
  }

  // updates character position and requests a rendered frame (semi recursivly)
  animate() {
    const loop = () => {
      this.character.update();
      this.scene.render();
      requestAnimationFrame(loop);
    };

    loop();
  }
}

// Start the front end
new WebApp();