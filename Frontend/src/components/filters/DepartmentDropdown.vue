<template>
  <div class="menu-container">
    <button class="menu-trigger" @click="store.toggleDeptDropdown()">
      <span>{{ departmentLabel }}</span>
      <span class="arrow">▼</span>
    </button>

    <div class="menu" v-if="store.showDeptDropdown">
      <input
        type="text"
        v-model="search"
        class="dept-searchBox"
        placeholder="Search department..."
      />
      <div
        class="menu-item"
        v-for="d in filteredDepartments"
        :key="d"
      >
        <label class="checkbox-row">
          <input
            type="checkbox"
            :value="d"
            v-model="store.filters.department"
          />
          {{ d }}
        </label>
      </div>
      <div v-if="filteredDepartments.length === 0" class="no-results">
        No results found
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed, ref } from "vue";
import { useEmployeeStore } from "../../store/employeeStore";

const store = useEmployeeStore();
const search = ref("");

const filteredDepartments = computed(() => {
  if (!search.value.trim()) return store.departments;
  return store.departments.filter((d) =>
    d.toLowerCase().includes(search.value.toLowerCase())
  );
});

const departmentLabel = computed(() => {
  return store.filters.department.length
    ? store.filters.department.join(", ")
    : "Select Department";
});

</script>

<style scoped>
.menu-container {
  margin-bottom: 18px;
  position: relative;
}

.menu-trigger {
  width: 100%;
  padding: 11px 14px;
  background: #fafafa;
  border: 1px solid #dcdcdc;
  border-radius: 10px;
  display: flex;
  justify-content: space-between;
  cursor: pointer;
  font-size: 14px;
}

.menu {
  position: absolute;
  top: 48px;
  width: 100%;
  background: #fff;
  border-radius: 12px;
  border: 1px solid #e2e2e2;
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.14);
  max-height: 240px;
  overflow-y: auto;
  z-index: 999;
  padding: 8px 0;
}

.dept-searchBox {
  width: 80%;
  padding: 8px 10px;
  border-radius: 10px;
  border: 1px solid #d4d4d4;
  font-size: 14px;
  margin: 8px 10px;
}

.menu-item {
  padding: 10px 16px;
}

.checkbox-row {
  display: flex;
  align-items: center;
  gap: 10px;
}
</style>
