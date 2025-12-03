<template>
  <div class="page-wrapper">
    <div class="top-bar">
      <SearchBar />

      <div class="right-buttons">
        <button @click="store.toggleFilters()">Filters</button>
        <SavedViewsDropdown />
        <ExportExcelButton />
      </div>
    </div>

    <FiltersDrawer />

    <AppliedFilters />

    <h2 class="list-title">Employee List</h2>
    <p class="subtitle">Showing all employees</p>

    <EmployeeTable />

    <Pagination />
  </div>
</template>

<script setup>
import { onMounted } from "vue";
import { useEmployeeStore } from "@/store/employeeStore";

import SearchBar from "@/components/search/SearchBar.vue";
import FiltersDrawer from "@/components/filters/FiltersDrawer.vue";
import AppliedFilters from "@/components/filters/AppliedFilters.vue";
import SavedViewsDropdown from "@/components/savedviews/SavedViewsDropdown.vue";
import EmployeeTable from "@/components/table/EmployeeTable.vue";
import Pagination from "@/components/table/Pagination.vue";
import ExportExcelButton from "@/components/common/ExportExcelButton.vue";

const store = useEmployeeStore();

onMounted(() => {
  store.loadDepartments();
  store.loadEmployees();
  store.loadViews();
});

</script>

<style scoped>
.page-wrapper {
  padding: 20px;
  font-family: "Inter", "Segoe UI", sans-serif;
  color: #333;
  margin-left: 10%;
  margin-right: 10%;
}

.top-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.right-buttons {
  display: flex;
  align-items: center;
  gap: 12px;
}

button {
  padding: 6px 12px;
  border-radius: 6px;
  border: 1px solid #ccc;
  background: #fafafa;
  cursor: pointer;
  transition: 0.2s;
}

button:hover:not([disabled]) {
  background-color: #eaeaea;
}

.list-title {
  margin-top: 20px;
  font-size: 22px;
}

.subtitle {
  margin-bottom: 15px;
  color: gray;
}
</style>
