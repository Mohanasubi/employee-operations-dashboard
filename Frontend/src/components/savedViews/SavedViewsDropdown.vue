<template>
  <div class="saved-view-dropdown">
    <button class="default-view-btn" @click="store.toggleSavedViews()">
      Saved Views ▾
    </button>

    <div class="dropdown-menu" v-if="store.showSavedViews">
      <div
        class="dropdown-item"
        v-for="view in store.savedViews"
        :key="view.id"
        @click="store.applySavedView(view)"
      >
        {{ view.viewName }}
      </div>

      <div v-if="store.savedViews.length === 0" class="dropdown-empty">
        No saved views
      </div>
    </div>
  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
const store = useEmployeeStore();
</script>

<style scoped>
.saved-view-dropdown {
  position: relative;
  display: inline-block;
}

.default-view-btn {
  background: #f0f0f0;
  padding: 7px 14px;
  border-radius: 6px;
  border: 1px solid #ccc;
  cursor: pointer;
}

.dropdown-menu {
  position: absolute;
  top: 40px;
  right: 0;
  background: #fff;
  width: 200px;
  box-shadow: 0 4px 10px rgba(0, 0, 0, 0.15);
  border-radius: 6px;
  z-index: 999;
  padding: 6px 0;
}

.dropdown-item {
  padding: 8px 12px;
  cursor: pointer;
  font-size: 14px;
}

.dropdown-item:hover {
  background: #e9ecef;
}

.dropdown-empty {
  padding: 10px;
  text-align: center;
  font-size: 12px;
  color: #777;
}
</style>
