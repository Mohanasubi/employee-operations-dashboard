<template>
  <div class="pagination">
    <button
      :disabled="store.pageNumber === 1 || store.isLoading"
      @click="store.changePage(store.pageNumber - 1)"
    >
      Prev
    </button>

    <span
      v-for="p in store.paginationPages"
      :key="p + '-pg'"
      @click="store.changePage(p)"
      class="pageBtn"
      :class="{ active: store.pageNumber === p, ellipsis: p === '...' }"
    >
      {{ p }}
    </span>

    <button
      :disabled="store.pageNumber === store.totalPages || store.isLoading"
      @click="store.changePage(store.pageNumber + 1)"
    >
      Next
    </button>

    <select
      v-model.number="store.pageSize"
      @change="store.changePageSize(store.pageSize)"
      style="margin-left:12px"
    >
      <option :value="5">5</option>
      <option :value="10">10</option>
      <option :value="20">20</option>
      <option :value="50">50</option>
    </select>
  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
const store = useEmployeeStore();
</script>

<style scoped>
.pagination {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-top: 20px;
}

.pageBtn {
  margin: 0 4px;
  cursor: pointer;
  padding: 4px 8px;
  border-radius: 4px;
  color: #686666;
}

.pageBtn:hover {
  background-color: #e0e0e0;
}

.pageBtn.active {
  background-color: #cfcdcd;
  color: rgb(3, 3, 3);
}

.pageBtn.ellipsis {
  cursor: default;
  color: #666;
}

button[disabled] {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>
