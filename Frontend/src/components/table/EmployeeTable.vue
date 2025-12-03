<template>
  <div class="table-wrapper">
    <table class="employee-table">
      <thead>
        <tr>
          <th @click="store.handleSort('Id')" class="sortable">
            <div class="table-head">
              Employee ID
              <div class="arrowBar">
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Id' && store.orderBy === 'asc' }"
                  >▲</span
                >
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Id' && store.orderBy === 'desc' }"
                  >▼</span
                >
              </div>
            </div>
          </th>

          <th @click="store.handleSort('Name')" class="sortable">
            <div class="table-head">
              Name
              <div class="arrowBar">
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Name' && store.orderBy === 'asc' }"
                  >▲</span
                >
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Name' && store.orderBy === 'desc' }"
                  >▼</span
                >
              </div>
            </div>
          </th>

          <th @click="store.handleSort('Department')" class="sortable">
            <div class="table-head">
              Department
              <div class="arrowBar">
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Department' && store.orderBy === 'asc' }"
                  >▲</span
                >
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Department' && store.orderBy === 'desc' }"
                  >▼</span
                >
              </div>
            </div>
          </th>

          <th @click="store.handleSort('Salary')" class="sortable">
            <div class="table-head">
              Salary
              <div class="arrowBar">
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Salary' && store.orderBy === 'asc' }"
                  >▲</span
                >
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'Salary' && store.orderBy === 'desc' }"
                  >▼</span
                >
              </div>
            </div>
          </th>

          <th @click="store.handleSort('DateOfJoining')" class="sortable">
            <div class="table-head">
              Date of Joining
              <div class="arrowBar">
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'DateOfJoining' && store.orderBy === 'asc' }"
                  >▲</span
                >
                <span
                  class="arrow"
                  :class="{ active: store.sortBy === 'DateOfJoining' && store.orderBy === 'desc' }"
                  >▼</span
                >
              </div>
            </div>
          </th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="emp in store.employees" :key="emp.id" style="text-align:center;">
          <td>{{ emp.id }}</td>
          <td class="empName"
              @click="store.openPopup(emp)">
            {{ emp.name }}
          </td>
          <td>{{ emp.department }}</td>
          <td>{{ emp.salary }}</td>
          <td>{{ formatDate(emp.dateOfJoining) }}</td>
        </tr>

        <tr v-if="!store.isLoading && store.employees.length === 0">
          <td colspan="5" style="text-align:center; padding:20px">
            No employees found
          </td>
        </tr>

        <tr v-if="store.isLoading">
          <td colspan="5" style="text-align:center; padding:20px">
            Loading...
          </td>
        </tr>
      </tbody>
    </table>

    <EmployeePopup 
    v-if="store.showPopup" 
    :employee="store.selectedEmployee"
     @close="store.showPopup = false"
/>

  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
import { formatDateDDMMYYYY } from "../../utils/date";
import EmployeePopup from "@/employeeDetails/employeePopup.vue";

const store = useEmployeeStore();
const formatDate = formatDateDDMMYYYY;
</script>

<style scoped>
.table-wrapper {
  background: #fff;
  border-radius: 10px;
  padding: 15px;
  margin-top: 15px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
}

.employee-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 14px;
}

.employee-table th {
  background: #f5f5f5;
  padding: 12px;
  font-weight: 600;
}

.employee-table td {
  padding: 12px;
  border-bottom: 1px solid #eee;
}

.employee-table tr:hover {
  background: #fafafa;
}

.table-head {
  display: flex;
  flex-direction: row;
  align-items: center;
  justify-content: center;
  gap: 5px;
}
.empName{
  cursor: pointer;
}
.empName:hover{
  color: blue;
}

.arrowBar {
  display: flex;
  flex-direction: column;
}

.arrow {
  font-size: 8px;
  color: #bbb;
}

.arrow.active {
  color: #000;
  font-weight: bold;
}

.sortable {
  cursor: pointer;
  user-select: none;
}
</style>
