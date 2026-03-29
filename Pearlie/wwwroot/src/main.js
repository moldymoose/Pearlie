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
    document.getElementById('searchBtn')
      .addEventListener('click', () => {
        this.handleSearch();
      });

    document.getElementById('naturalSearchBtn')
      .addEventListener('click', () => {
        this.handleNaturalSearch();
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
    const state = document.getElementById('input').value;

    this.character.showSpeech(`Searching in ${state}`);
    this.ui.showPanel();

    this.character.move(0.1, 0.6);

    const data = await API.fetchProviders(state);

    this.groupedProviders = this.groupProviders(data);
    this.currentPage = 1;

    this.renderProviders();
  }

  // Sends raw natural language input to the NER-backed search endpoint
  async handleNaturalSearch() {
    const query = document.getElementById('input').value;

    this.character.showSpeech(`Let me find that for you...`);
    this.ui.showPanel();

    this.character.move(0.1, 0.6);

    const data = await API.fetchProvidersNatural(query);

    this.groupedProviders = this.groupProviders(data);
    this.currentPage = 1;

    this.renderProviders();
  }

  // Takes the raw provider data and groups the relevant data
  groupProviders(raw) {
    const grouped = {};

    raw.forEach(p => {
      const name = `${p.name.first} ${p.name.last}`;

      if (!grouped[name]) {
        grouped[name] = {
          npi: p.npi,
          type: p.type,
          specialty: p.specialty?.join(', ') || '',
          addresses: []
        };
      }

      p.addresses?.forEach(a => {
        grouped[name].addresses.push({
          address: a.address,
          address_2: a.address_2,
          city: a.city,
          state: a.state,
          zip: a.zip,
          phone: a.phone
        });
      });
    });

    return grouped;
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