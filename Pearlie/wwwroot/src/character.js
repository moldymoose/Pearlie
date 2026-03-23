import * as THREE from 'three';

export class Character {
  constructor(scene, camera) {
    this.bubble = document.getElementById('speechBubble');

    this.scene = scene;
    this.camera = camera;

    this.model = null;

    this.raycaster = new THREE.Raycaster();
    this.ndc = new THREE.Vector2();
    this.plane = new THREE.Plane(new THREE.Vector3(0, 0, 1), 0);
    this.target = new THREE.Vector3();
  }

  showSpeech(text) {
    this.bubble.innerText = text;
    this.bubble.style.display = 'block';

    setTimeout(() => {
      this.bubble.style.display = 'none';
    }, 3000);
  }

  setModel(gltf) {
    this.model = gltf.scene;
    this.scene.add(this.model);
    this.model.position.set(0, 0, 0);
  }

  move(leftPercent = 0.5, topPercent = 0.5) {
    this.ndc.x = leftPercent * 2 - 1;
    this.ndc.y = (1 - topPercent) * 2 - 1;
    this.bubble.style.left = `${leftPercent * 100}%`;
    this.bubble.style.top = `${topPercent * 100}%`;
  }

  update() {
    if (!this.model) return;

    this.raycaster.setFromCamera(this.ndc, this.camera);
    this.raycaster.ray.intersectPlane(this.plane, this.target);

    this.model.position.lerp(this.target, 0.08);
    this.model.lookAt(this.camera.position);
  }
}