<template>
  <div class="popup-overlay" @click.self="close">
    <div class="popup-card">

      <button class="close-btn" @click="close">×</button>

      <h2 class="employee-title">{{ employee.name }}</h2>

      <div class="details-grid">
        <p><strong>Address:</strong> {{ employee.address }}</p>
        <p><strong>City:</strong> {{ employee.city }}</p>
        <p><strong>State:</strong> {{ employee.state }}</p>
        <p><strong>Country:</strong> {{ employee.country }}</p>

        <p><strong>Phone:</strong> {{ employee.phoneNumber }}</p>
        <p><strong>Email:</strong> {{ employee.email }}</p>

        <p><strong>Gender:</strong> {{ employee.gender }}</p>
        <p><strong>Age:</strong> {{ employee.age }}</p>

        <p><strong>Marital Status:</strong> {{ employee.maritalStatus }}</p>
        <p><strong>Manager:</strong> {{ employee.manager }}</p>
        <p><strong>Blood Group:</strong> {{ employee.bloodGroup }}</p>
      </div>

    </div>
  </div>
</template>

<script setup>
const props = defineProps({
  employee: Object,
});

const emits = defineEmits(["close"]);
const close = () => emits("close");
</script>

<style scoped>
/* Overlay Background */
.popup-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.55);
  backdrop-filter: blur(3px);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 2000;
  animation: fadeIn 0.2s ease-out;
}

/* Modal Box */
.popup-card {
  background: white;
  width: 450px;
  max-height: 80vh;
  padding: 25px;
  border-radius: 14px;
  box-shadow: 0 10px 35px rgba(0,0,0,0.25);
  position: relative;
  overflow-y: auto;
  animation: scaleIn 0.2s ease-out;
}

/* Close Button */
.close-btn {
  position: absolute;
  right: 12px;
  top: 12px;
  background: #ff4f4f;
  border: none;
  color: white;
  font-size: 20px;
  border-radius: 50%;
  width: 30px;
  height: 30px;
  cursor: pointer;
  transition: 0.2s ease;
}
.close-btn:hover {
  background: #d63030;
}

/* Title */
.employee-title {
  margin-bottom: 15px;
  text-align: center;
  font-size: 22px;
  font-weight: 600;
  color: #333;
}

/* Details Layout */
.details-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px 20px;
  margin-top: 15px;
}

.details-grid p {
  background: #f8f8f8;
  padding: 10px;
  border-radius: 8px;
  border: 1px solid #e5e5e5;
  font-size: 14px;
  margin: 0;
}

/* Animation */
@keyframes fadeIn {
  from { opacity: 0; }
  to { opacity: 1; }
}

@keyframes scaleIn {
  from { transform: scale(0.96); opacity: 0; }
  to { transform: scale(1); opacity: 1; }
}
</style>
