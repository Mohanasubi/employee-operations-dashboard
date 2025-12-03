<template>
  <div class="popup-overlay" v-if="store.showSaveViewPopup">
    <div class="popup-container">
      <h2 class="popup-title">Save Custom View</h2>

      <label class="popup-label">View Name</label>
      <input
        type="text"
        v-model="store.saveViewName"
        placeholder="Enter view name"
        class="popup-input"
      />

      <div class="popup-actions">
        <button class="cancel-btn" @click="store.closeSaveViewPopup()">
          Cancel
        </button>
        <button class="submit-btn" @click="store.saveView()">Save</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
const store = useEmployeeStore();
</script>

<style scoped>
/* reuse your popup styles */
.popup-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.55);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9998;
}

.popup-container {
  background: #fff;
  padding: 25px 30px;
  width: 400px;
  border-radius: 10px;
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
}

.popup-title {
  margin: 0 0 15px;
  font-size: 20px;
  font-weight: bold;
}

.popup-label {
  display: block;
  margin-bottom: 6px;
  font-size: 14px;
  font-weight: 600;
}

.popup-input {
  width: 100%;
  padding: 10px;
  border: 1px solid #d0d0d0;
  border-radius: 6px;
  font-size: 14px;
  margin-bottom: 15px;
}

.popup-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

.cancel-btn,
.submit-btn {
  padding: 8px 16px;
  border-radius: 6px;
  font-size: 14px;
  cursor: pointer;
  border: none;
}

.cancel-btn {
  background: #d3d3d3;
}

.submit-btn {
  background: #0d6efd;
  color: #fff;
}
</style>
